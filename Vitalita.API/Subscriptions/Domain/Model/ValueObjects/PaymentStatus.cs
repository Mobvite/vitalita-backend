namespace Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Result of a charge attempt.
/// </summary>
public enum PaymentStatus
{
    /// <summary>The gateway authorized the charge.</summary>
    Approved,

    /// <summary>The gateway declined the charge (card declined, expired token, ...).</summary>
    Rejected
}
