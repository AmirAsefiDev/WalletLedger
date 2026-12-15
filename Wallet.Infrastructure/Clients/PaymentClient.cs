using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Wallet.Application.Common.Interfaces.Infrastructure;

namespace Wallet.Infrastructure.Clients;

public class PaymentClient : IPaymentClients
{
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public PaymentClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PaymentChargeResponse> ChargeAsync(Guid topUpId, Guid userId, Guid walletId, long amountMinor,
        string currency,
        CancellationToken ct)
    {
        using var requestMessage = new HttpRequestMessage(HttpMethod.Post, "api/payments/charge")
        {
            Content = JsonContent.Create(new
            {
                topUpId,
                walletId,
                amountMinor,
                currency
            })
        };
        requestMessage.Headers.Add("Idempotency-Key", topUpId.ToString());
        requestMessage.Headers.Add("X-User-Id", userId.ToString());

        using var response = await _httpClient.SendAsync(requestMessage, ct);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PaymentChargeResponse>(JsonOptions, ct);
        return result ?? throw new InvalidOperationException("Payment.API returned an empty response body.");
    }
}