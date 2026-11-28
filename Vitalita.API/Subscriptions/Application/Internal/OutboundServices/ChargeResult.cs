namespace Vitalita.API.Subscriptions.Application.Internal.OutboundServices;

/// <summary>
///     Outcome of a charge, independent of the gateway.
/// </summary>
/// <param name="Outcome">Approved, declined or unavailable.</param>
/// <param name="TransactionId">Gateway charge identifier (<c>chr_...</c>), when the gateway created one.</param>
/// <param name="UserMessage">Message for the customer given by the gateway (declined charges).</param>
/// <param name="Code">Gateway reason code (for example <c>insufficient_funds</c>), for the logs.</param>
public record ChargeResult(ChargeOutcome Outcome, string? TransactionId, string? UserMessage = null, string? Code = null)
{
    /// <summary>Creates an approved result.</summary>
    public static ChargeResult Approved(string transactionId) => new(ChargeOutcome.Approved, transactionId);

    /// <summary>Creates a declined result.</summary>
    public static ChargeResult Declined(string? transactionId, string? userMessage, string? code) =>
        new(ChargeOutcome.Declined, transactionId, userMessage, code);

    /// <summary>Creates a result for a gateway that could not process the charge.</summary>
    public static ChargeResult Unavailable(string? code) => new(ChargeOutcome.Unavailable, null, null, code);
}

/// <summary>
///     Possible outcomes of a charge.
/// </summary>
public enum ChargeOutcome
{
    /// <summary>The charge was authorized.</summary>
    Approved,

    /// <summary>The charge was declined (card declined, invalid or used token, 3-D Secure required, ...).</summary>
    Declined,

    /// <summary>The gateway did not answer, failed, or rejected the merchant credentials. Nothing was charged.</summary>
    Unavailable
}
