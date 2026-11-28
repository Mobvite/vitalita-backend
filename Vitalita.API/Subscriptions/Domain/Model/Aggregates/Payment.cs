using Vitalita.API.Shared.Domain.Model;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Aggregates;

/// <summary>
///     Payment aggregate root: one charge attempt for a subscription, approved or rejected by the gateway.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>The amount is always the plan price computed by the server, never the one sent by a client.</description></item>
///         <item><description>Payments are immutable records: there is no update or delete.</description></item>
///         <item><description>The Culqi token is never stored; <see cref="TransactionId" /> is the Culqi charge (<c>chr_...</c>).</description></item>
///     </list>
/// </remarks>
public class Payment : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected Payment()
    {
    }

    private Payment(int subscriptionId, decimal amount, PaymentMethod method, string? transactionId,
        PaymentStatus status, DateTime paidAt) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(subscriptionId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        SubscriptionId = subscriptionId;
        Amount = amount;
        PaymentMethod = method;
        TransactionId = string.IsNullOrWhiteSpace(transactionId) ? null : transactionId.Trim();
        Status = status;
        PaidAt = paidAt;
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the paid subscription.</summary>
    public int SubscriptionId { get; private set; }

    /// <summary>Gets the charged amount in soles.</summary>
    public decimal Amount { get; private set; }

    /// <summary>Gets the payment method.</summary>
    public PaymentMethod PaymentMethod { get; private set; }

    /// <summary>Gets the gateway charge identifier; <c>null</c> when the gateway did not create a charge.</summary>
    public string? TransactionId { get; private set; }

    /// <summary>Gets the result of the charge.</summary>
    public PaymentStatus Status { get; private set; }

    /// <summary>Gets the instant of the charge attempt (UTC).</summary>
    public DateTime PaidAt { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Records a charge authorized by the gateway.
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when the transaction identifier is missing.</exception>
    public static Payment Approved(int subscriptionId, decimal amount, PaymentMethod method, string transactionId,
        DateTime paidAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(transactionId);
        return new Payment(subscriptionId, amount, method, transactionId, PaymentStatus.Approved, paidAt);
    }

    /// <summary>
    ///     Records a charge declined by the gateway.
    /// </summary>
    public static Payment Rejected(int subscriptionId, decimal amount, PaymentMethod method, string? transactionId,
        DateTime paidAt) =>
        new(subscriptionId, amount, method, transactionId, PaymentStatus.Rejected, paidAt);
}
