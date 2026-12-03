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
    public async Task<string> CreateOrderAsync(decimal amount, string currency = "USD")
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
}