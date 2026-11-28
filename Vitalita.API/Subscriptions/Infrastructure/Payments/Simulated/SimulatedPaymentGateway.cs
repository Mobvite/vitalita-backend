using Vitalita.API.Subscriptions.Application.Internal.OutboundServices;

namespace Vitalita.API.Subscriptions.Infrastructure.Payments.Simulated;

/// <summary>
///     <see cref="IPaymentGateway" /> used when <c>Culqi:SecretKey</c> is not configured (local runs, tests, demos).
/// </summary>
/// <remarks>
///     It approves every charge except the ones whose token contains the test card <c>4000000000000002</c> (for
///     example <c>tkn_sim_4000000000000002</c>), so the rejected payment scenario can be shown. Nothing is sent to
///     Culqi, and every charge writes a warning to the log.
/// </remarks>
/// <param name="logger">Logger.</param>
public class SimulatedPaymentGateway(ILogger<SimulatedPaymentGateway> logger) : IPaymentGateway
{
    /// <summary>Test card that the simulator always declines.</summary>
    public const string RejectedCard = "4000000000000002";

    /// <inheritdoc />
    public Task<ChargeResult> ChargeAsync(ChargeRequest request, CancellationToken cancellationToken = default)
    {
        var rejected = request.Token.Value.Contains(RejectedCard, StringComparison.Ordinal);
        logger.LogWarning(
            "Culqi:SecretKey is not configured: SIMULATED charge of {AmountInCents} {Currency} for subscription {SubscriptionId} {Result}",
            request.AmountInCents, request.CurrencyCode, request.SubscriptionId, rejected ? "declined" : "approved");

        return Task.FromResult(rejected
            ? ChargeResult.Declined(null, null, "card_declined")
            : ChargeResult.Approved($"chr_sim_{Guid.NewGuid():N}"[..24]));
    }
}
