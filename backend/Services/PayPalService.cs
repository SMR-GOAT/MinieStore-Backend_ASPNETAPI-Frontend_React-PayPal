using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace MiniStore.Api.Services;

public class PayPalService : IPayPalService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public PayPalService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    // جلب Access Token من PayPal عبر Basic Auth
    private async Task<string> GetAccessTokenAsync()
    {
        var clientId = _config["PayPalSettings:ClientId"];
        var secret = _config["PayPalSettings:Secret"];
        var baseUrl = _config["PayPalSettings:BaseUrl"];

        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{secret}"));
        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/v1/oauth2/token")
        {
            Content = new StringContent("grant_type=client_credentials", Encoding.UTF8, "application/x-www-form-urlencoded")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var node = JsonNode.Parse(json);
        return node!["access_token"]!.ToString();
    }

    // إنشاء طلب دفع على خوادم PayPal
    // تعديل التوقيع
public async Task<string> CreateOrderAsync(decimal amount, int internalOrderId, string currency = "USD")
    {
        var accessToken = await GetAccessTokenAsync();
        var baseUrl = _config["PayPalSettings:BaseUrl"];

        var payload = new
{
    intent = "CAPTURE",
    purchase_units = new[]
    {
        new
        {
            custom_id = internalOrderId.ToString(), // رقم الطلب في نظامنا
            amount = new
            {
                currency_code = currency,
                value = amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)
            }
        }
    }
};

        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/v2/checkout/orders")
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var node = JsonNode.Parse(json);
        return node!["id"]!.ToString(); // PayPal Order ID
    }

    // قبض وتأكيد الدفعة
    public async Task<(bool Success, string CaptureId, string Status)> CapturePaymentAsync(string payPalOrderId)
    {
        var accessToken = await GetAccessTokenAsync();
        var baseUrl = _config["PayPalSettings:BaseUrl"];

        var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/v2/checkout/orders/{payPalOrderId}/capture")
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            return (false, string.Empty, "Failed");

        var json = await response.Content.ReadAsStringAsync();
        var node = JsonNode.Parse(json);

        var status = node!["status"]?.ToString() ?? "UNKNOWN";
        var captureId = node["purchase_units"]?[0]?["payments"]?["captures"]?[0]?["id"]?.ToString() ?? string.Empty;

        return (status == "COMPLETED", captureId, status);
    }

    public async Task<bool> VerifyWebhookSignatureAsync(HttpRequest request, string requestBody)
{
    var webhookId = _config["PayPalSettings:WebhookId"];
    if (string.IsNullOrEmpty(webhookId))
        return true; // في بيئة الاختبار إذا لم تضع ID لتسهيل التجربة

    var accessToken = await GetAccessTokenAsync();
    var baseUrl = _config["PayPalSettings:BaseUrl"];

    // استخراج ترويسات التوقيع التي ترسلها باي بال مع الـ Webhook
    var payload = new
    {
        auth_algo = request.Headers["paypal-auth-algo"].ToString(),
        cert_url = request.Headers["paypal-cert-url"].ToString(),
        transmission_id = request.Headers["paypal-transmission-id"].ToString(),
        transmission_sig = request.Headers["paypal-transmission-sig"].ToString(),
        transmission_time = request.Headers["paypal-transmission-time"].ToString(),
        webhook_id = webhookId,
        webhook_event = JsonNode.Parse(requestBody)
    };

    var verifyRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/v1/notifications/verify-webhook-signature")
    {
        Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
    };
    verifyRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

    var response = await _httpClient.SendAsync(verifyRequest);
    if (!response.IsSuccessStatusCode)
        return false;

    var json = await response.Content.ReadAsStringAsync();
    var node = JsonNode.Parse(json);
    return node!["verification_status"]?.ToString() == "SUCCESS";
}
}