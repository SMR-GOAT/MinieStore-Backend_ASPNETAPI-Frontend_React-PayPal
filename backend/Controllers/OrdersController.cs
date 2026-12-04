using System.Security.Claims;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniStore.Api.Data;
using MiniStore.Api.DTOs;
using MiniStore.Api.Entities;
using MiniStore.Api.Services;

namespace MiniStore.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IPayPalService _payPalService;

  public OrdersController(AppDbContext context, IPayPalService payPalService)
{
    _context = context;
    _payPalService = payPalService;
}

// 1. بدء عملية دفع الطلب وتوليد PayPal Order ID
[HttpPost("{id:int}/create-paypal-order")]
public async Task<IActionResult> CreatePayPalOrder(int id)
{
    var userId = GetCurrentUserId();
    var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

    if (order == null)
        return NotFound(new { message = "الطلب غير موجود" });

    if (order.Status == "Paid")
        return BadRequest(new { message = "الطلب مدفوع مسبقاً" });

    // توليد الطلب على PayPal (نعتمد USD لتوافق بيئة Sandbox العالمية)
    var payPalOrderId = await _payPalService.CreateOrderAsync(order.TotalAmount, order.Id, "USD");

    order.PayPalOrderId = payPalOrderId;
    await _context.SaveChangesAsync();

    return Ok(new { payPalOrderId });
}

// 2. تأكيد وقبض الدفعة بعد موافقة العميل
[HttpPost("{id:int}/capture-paypal-order")]
public async Task<IActionResult> CapturePayPalOrder(int id)
{
    var userId = GetCurrentUserId();
    var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);

    if (order == null || string.IsNullOrEmpty(order.PayPalOrderId))
        return NotFound(new { message = "الطلب أو بيانات الدفع غير موجودة" });

    var (success, captureId, status) = await _payPalService.CapturePaymentAsync(order.PayPalOrderId);

    if (!success)
        return BadRequest(new { message = $"فشلت عملية الدفع. الحالة: {status}" });

    // تحديث حالة الطلب إلى مدفوع
    order.Status = "Paid";
    order.PayPalCaptureId = captureId;
    await _context.SaveChangesAsync();

    return Ok(new { message = "تمت عملية الدفع وتأكيد الطلب بنجاح", captureId });
}

    // عرض جميع طلبات المستخدم الحالي
    [HttpGet]
    public async Task<ActionResult<List<OrderResponseDto>>> GetMyOrders()
    {
        var userId = GetCurrentUserId();

        var orders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ProjectToType<OrderResponseDto>()
            .ToListAsync();

        return Ok(orders);
    }

    // تفاصيل طلب محدد برقم الـ Id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponseDto>> GetById(int id)
    {
        var userId = GetCurrentUserId();

        var order = await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == id && o.UserId == userId)
            .ProjectToType<OrderResponseDto>()
            .FirstOrDefaultAsync();

        if (order == null)
            return NotFound(new { message = "الطلب غير موجود" });

        return Ok(order);
    }

    // إنشاء طلب جديد
    [HttpPost]
    public async Task<ActionResult<OrderResponseDto>> Create([FromBody] CreateOrderRequestDto dto)
    {
        var userId = GetCurrentUserId();

        // استخراج معرفات المنتجات المطلوبة دفعة واحدة
        var productIds = dto.Items.Select(i => i.ProductId).Distinct().ToList();

        var products = await _context.Products
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        // التحقق من وجود المنتجات وكفاية المخزون
        foreach (var item in dto.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var product))
                return BadRequest(new { message = $"المنتج برقم {item.ProductId} غير متوفر" });

            if (product.Stock < item.Quantity)
                return BadRequest(new { message = $"الكمية المطلوبة للمنتج '{product.Name}' غير متاحة في المخزون" });
        }

        // بناء الطلب وبنوده وحساب الإجمالي من أسعار السيرفر
        var order = new Order
        {
            UserId = userId,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var product = products[item.ProductId];
            var itemTotal = product.Price * item.Quantity;
            total += itemTotal;

            // خصم المخزون
            product.Stock -= item.Quantity;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                UnitPrice = product.Price,
                Quantity = item.Quantity
            });
        }

        order.TotalAmount = total;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // إعادة قراءة الطلب مع بيانات المنتجات لتحويله إلى DTO كامل
        var createdOrder = await _context.Orders
            .AsNoTracking()
            .Where(o => o.Id == order.Id)
            .ProjectToType<OrderResponseDto>()
            .FirstAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, createdOrder);
    }

    private int GetCurrentUserId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.Parse(idClaim!);
    }
}