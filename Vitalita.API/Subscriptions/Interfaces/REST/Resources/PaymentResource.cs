using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Resources;

/// <summary>
///     Charge attempt for a subscription.
/// </summary>
/// <param name="Id">Payment identifier.</param>
/// <param name="SubscriptionId">Paid subscription.</param>
/// <param name="Amount">Charged amount in soles (the plan price).</param>
/// <param name="PaymentMethod">CreditCard or Yape.</param>
/// <param name="TransactionId">Culqi charge (<c>chr_...</c>); <c>null</c> when the gateway did not create one.</param>
/// <param name="Status">Approved or Rejected.</param>
/// <param name="PaidAt">Instant of the charge attempt (UTC).</param>
public record PaymentResource(
    int Id,
    int SubscriptionId,
    decimal Amount,
    PaymentMethod PaymentMethod,
    string? TransactionId,
    PaymentStatus Status,
    DateTime PaidAt);
