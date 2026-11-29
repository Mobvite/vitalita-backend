namespace Vitalita.API.Subscriptions.Application.Internal.OutboundServices;

/// <summary>
///     Outbound port to the payment gateway (anti-corruption layer).
/// </summary>
/// <remarks>
///     Implementations live in Infrastructure (Culqi, or a simulator when Culqi is not configured). Gateway objects,
///     status codes and error formats never leave the implementation: the application only sees
///     <see cref="ChargeResult" />.
/// </remarks>
public interface IPaymentGateway
{
    /// <summary>
    ///     Charges an amount to the card or Yape account represented by a token.
    /// </summary>
    /// <param name="request">The charge data.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The outcome. Network and gateway failures are returned as <see cref="ChargeOutcome.Unavailable" />.</returns>
    Task<ChargeResult> ChargeAsync(ChargeRequest request, CancellationToken cancellationToken = default);
}
