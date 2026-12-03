namespace MiniStore.Api.Services;

public interface IPayPalService
{
    Task<string> CreateOrderAsync(decimal amount, string currency = "USD");
    Task<(bool Success, string CaptureId, string Status)> CapturePaymentAsync(string payPalOrderId);
}