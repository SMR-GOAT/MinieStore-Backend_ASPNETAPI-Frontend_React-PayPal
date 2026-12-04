using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStore.Api.Data;
using MiniStore.Api.Entities;
using MiniStore.Api.Services;

namespace MiniStore.Api.Controllers;

[ApiController]
[Route("api/payments/webhook")]
public class PaymentsWebhookController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPayPalService _payPalService;
    private readonly ILogger<PaymentsWebhookController> _logger;
    private readonly IWebHostEnvironment _env;

    public PaymentsWebhookController(
        AppDbContext context, 
        IPayPalService payPalService, 
        ILogger<PaymentsWebhookController> logger,
        IWebHostEnvironment env)
    {
        _context = context;
        _payPalService = payPalService;
        _logger = logger;
        _env = env;
    }

    [HttpPost]
    public async Task<IActionResult> HandlePayPalWebhook()
    {
        // 1. تفعيل إمكانية إعادة قراءة الـ Stream وتجنب إغلاقه المفاجئ
        Request.EnableBuffering();
        string requestBody;
        using (var reader = new StreamReader(Request.Body, leaveOpen: true))
        {
            requestBody = await reader.ReadToEndAsync();
            Request.Body.Position = 0;
        }

        if (string.IsNullOrWhiteSpace(requestBody))
        {
            _logger.LogWarning("Empty webhook body received.");
            return BadRequest(new { message = "Empty body" });
        }

        // 2. التحقق من التوقيع (نتجاوزه فقط في التطوير إذا لم يتم ضبط WebhookId)
        if (!_env.IsDevelopment())
        {
            var isValid = await _payPalService.VerifyWebhookSignatureAsync(Request, requestBody);
            if (!isValid)
            {
                _logger.LogWarning("PayPal Webhook signature verification failed.");
                return BadRequest(new { message = "Invalid signature" });
            }
        }

        // 3. تحليل بيانات الحدث
        JsonNode? eventNode;
        try
        {
            eventNode = JsonNode.Parse(requestBody);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse webhook JSON.");
            return BadRequest(new { message = "Invalid JSON" });
        }

        var eventType = eventNode?["event_type"]?.ToString();
        var resource = eventNode?["resource"];

        if (resource == null)
        {
            return Ok(); // الرد بـ 200 لتجنب إعادة الإرسال من باي بال
        }

        _logger.LogInformation("Received PayPal Webhook Event: {EventType}", eventType);

        // 4. معالجة الأحداث
        switch (eventType)
        {
            case "PAYMENT.CAPTURE.COMPLETED":
                var captureId = resource["id"]?.ToString();
                
                // استخراج معرف الطلب: نفحص custom_id المباشر أو داخل supplementary_data
                var customOrderId = resource["custom_id"]?.ToString() 
                                    ?? resource["supplementary_data"]?["related_ids"]?["order_id"]?.ToString();

                Order? order = null;

                if (!string.IsNullOrEmpty(customOrderId) && int.TryParse(customOrderId, out var orderId))
                {
                    order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
                }

                // محاولة مطابقة بديلة عبر PayPalCaptureId أو PayPalOrderId
                if (order == null && !string.IsNullOrEmpty(captureId))
                {
                    order = await _context.Orders.FirstOrDefaultAsync(o => o.PayPalCaptureId == captureId);
                }

                if (order != null && order.Status != "Paid")
                {
                    order.Status = "Paid";
                    order.PayPalCaptureId = captureId;
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Order #{OrderId} marked as Paid via Webhook.", order.Id);
                }
                else if (order == null)
                {
                    _logger.LogWarning("No matching order found for capture ID: {CaptureId}", captureId);
                }
                break;

            case "PAYMENT.CAPTURE.DENIED":
                var deniedCaptureId = resource["id"]?.ToString();
                var failedOrder = await _context.Orders.FirstOrDefaultAsync(o => o.PayPalCaptureId == deniedCaptureId);
                if (failedOrder != null)
                {
                    failedOrder.Status = "PaymentFailed";
                    await _context.SaveChangesAsync();
                    _logger.LogWarning("Order #{OrderId} marked as PaymentFailed via Webhook.", failedOrder.Id);
                }
                break;

            default:
                _logger.LogInformation("Event {EventType} ignored.", eventType);
                break;
        }

        return Ok();
    }
}