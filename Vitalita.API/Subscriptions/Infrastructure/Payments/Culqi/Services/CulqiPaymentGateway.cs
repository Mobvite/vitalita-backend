using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;
using Vitalita.API.Subscriptions.Application.Internal.OutboundServices;
using Vitalita.API.Subscriptions.Infrastructure.Payments.Culqi.Configuration;

namespace Vitalita.API.Subscriptions.Infrastructure.Payments.Culqi.Services;

/// <summary>
///     <see cref="IPaymentGateway" /> that creates charges with the Culqi API (<c>POST /v2/charges</c>).
/// </summary>
/// <remarks>
///     <para>
///         Request: <c>Authorization: Bearer sk_...</c> and a JSON body with <c>amount</c> (integer, cents),
///         <c>currency_code</c>, <c>email</c>, <c>source_id</c> (<c>tkn_...</c> or <c>ype_...</c>), <c>description</c>
///         and <c>metadata</c>.
///     </para>
///     <para>
///         Response: <c>201</c> is an approved charge (<c>id</c> = <c>chr_...</c>); <c>200</c> means the bank asks for
///         3-D Secure, which this API does not support yet, so it is treated as declined; other <c>4xx</c> are declines
///         (<c>object: "error"</c> with <c>user_message</c>, <c>decline_code</c> and, for bank declines,
///         <c>charge_id</c>); <c>401</c>/<c>403</c> and <c>5xx</c> mean the gateway cannot be used.
///     </para>
///     <para>The secret key, the token and the customer email are never logged.</para>
/// </remarks>
/// <param name="httpClient">HTTP client configured with the Culqi base address and timeout.</param>
/// <param name="settings">Culqi settings.</param>
/// <param name="logger">Logger.</param>
public class CulqiPaymentGateway(
    HttpClient httpClient,
    IOptions<CulqiSettings> settings,
    ILogger<CulqiPaymentGateway> logger)
    : IPaymentGateway
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    /// <inheritdoc />
    public async Task<ChargeResult> ChargeAsync(ChargeRequest request, CancellationToken cancellationToken = default)
    {
        var body = new CulqiChargeRequest(request.AmountInCents, request.CurrencyCode, request.Email,
            request.Token.Value, request.Description,
            new Dictionary<string, string> { ["subscription_id"] = request.SubscriptionId.ToString() });

        using var message = new HttpRequestMessage(HttpMethod.Post, "charges");
        message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", settings.Value.SecretKey);
        message.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        message.Content = JsonContent.Create(body, options: JsonOptions);

        try
        {
            using var response = await httpClient.SendAsync(message, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            return ToResult(response.StatusCode, content);
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Culqi could not be reached");
            return ChargeResult.Unavailable("network_error");
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(ex, "Culqi did not answer in time");
            return ChargeResult.Unavailable("timeout");
        }
    }

    private ChargeResult ToResult(HttpStatusCode statusCode, string content)
    {
        var status = (int)statusCode;
        switch (status)
        {
            case StatusCodes.Status201Created:
                var charge = Deserialize<CulqiCharge>(content);
                if (charge?.Id is { Length: > 0 } id) return ChargeResult.Approved(id);
                logger.LogError("Culqi answered 201 without a charge id");
                return ChargeResult.Unavailable("invalid_response");

            case StatusCodes.Status200OK:
                logger.LogWarning("Culqi requires 3-D Secure authentication for this card; the charge was not made");
                return ChargeResult.Declined(null, null, "3ds_required");

            case StatusCodes.Status401Unauthorized or StatusCodes.Status403Forbidden:
                logger.LogError("Culqi rejected the secret key ({Status}). Check Culqi:SecretKey", status);
                return ChargeResult.Unavailable("authentication_error");

            case >= StatusCodes.Status500InternalServerError:
                logger.LogError("Culqi failed with {Status}", status);
                return ChargeResult.Unavailable("gateway_error");
        }

        var error = Deserialize<CulqiError>(content);
        if (error is null)
        {
            logger.LogError("Culqi answered {Status} with an unexpected body", status);
            return ChargeResult.Unavailable("invalid_response");
        }

        logger.LogInformation(
            "Culqi declined the charge ({Status}): type {Type}, code {Code}, decline code {DeclineCode}, charge {ChargeId}: {MerchantMessage}",
            status, error.Type, error.Code, error.DeclineCode, error.ChargeId, error.MerchantMessage ?? error.Message);
        return ChargeResult.Declined(error.ChargeId, error.UserMessage, error.DeclineCode ?? error.Code ?? error.Type);
    }

    private T? Deserialize<T>(string content) where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(content, JsonOptions);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Culqi answered a body that is not valid JSON");
            return null;
        }
    }

    private sealed record CulqiChargeRequest(
        int Amount,
        string CurrencyCode,
        string Email,
        string SourceId,
        string Description,
        IReadOnlyDictionary<string, string> Metadata);

    private sealed record CulqiCharge(string? Id, string? Object);

    private sealed record CulqiError(
        string? Object,
        string? Type,
        string? Code,
        string? DeclineCode,
        string? ChargeId,
        string? MerchantMessage,
        string? UserMessage,
        string? Message);
}
