namespace MiniStore.Api.Services;

public interface IPayPalService
{
    Task<string> CreateOrderAsync(decimal amount, int internalOrderId, string currency = "USD");
    Task<(bool Success, string CaptureId, string Status)> CapturePaymentAsync(string payPalOrderId);
    Task<bool> VerifyWebhookSignatureAsync(HttpRequest request, string requestBody);
}