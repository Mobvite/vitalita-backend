using Vitalita.API.Shared.Domain.Model;
using Vitalita.API.Subscriptions.Domain.Model.Exceptions;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Aggregates;

/// <summary>
///     Subscription aggregate root: links a user with a plan.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>The free plan starts <see cref="SubscriptionStatus.Active" /> with no end date.</description></item>
///         <item><description>A paid plan starts <see cref="SubscriptionStatus.Pending" /> and only becomes active with an approved payment, which sets <see cref="EndDate" /> by the billing period.</description></item>
///         <item><description>Paying an active subscription again extends it from its current end date (renewal).</description></item>
///         <item><description>An active subscription whose end date passed is <see cref="SubscriptionStatus.Expired" />.</description></item>
///         <item><description>The only status a client can set is <see cref="SubscriptionStatus.Cancelled" />, which is final. There is no delete.</description></item>
///         <item><description>The user and the plan never change: changing plan is a new subscription.</description></item>
///     </list>
/// </remarks>
public class Subscription : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected Subscription()
    {
    }

    /// <summary>
    ///     Starts a subscription to a plan.
    /// </summary>
    /// <param name="userId">Owner user.</param>
    /// <param name="plan">The contracted plan.</param>
    /// <param name="utcNow">Current instant.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="userId" /> is not positive.</exception>
    public Subscription(int userId, Plan plan, DateTime utcNow) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        ArgumentNullException.ThrowIfNull(plan);
        UserId = userId;
        PlanId = plan.Id;
        StartDate = utcNow;
        EndDate = null;
        Status = plan.IsFree ? SubscriptionStatus.Active : SubscriptionStatus.Pending;
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the owner user (IAM).</summary>
    public int UserId { get; private set; }

    /// <summary>Gets the contracted plan.</summary>
    public int PlanId { get; private set; }

    /// <summary>Gets the start of the subscription, or of the current paid period after a reactivation (UTC).</summary>
    public DateTime StartDate { get; private set; }

    /// <summary>Gets the end of the paid period (UTC); <c>null</c> for the free plan and while pending.</summary>
    public DateTime? EndDate { get; private set; }

    /// <summary>Gets the status.</summary>
    public SubscriptionStatus Status { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Gets a value indicating whether the subscription is active or waiting for its first payment.
    /// </summary>
    public bool IsCurrent => Status is SubscriptionStatus.Active or SubscriptionStatus.Pending;

    /// <summary>
    ///     Marks the subscription as expired when its paid period already ended.
    /// </summary>
    /// <param name="utcNow">Current instant.</param>
    /// <returns><c>true</c> when the status changed.</returns>
    public bool ExpireIfDue(DateTime utcNow)
    {
        if (Status != SubscriptionStatus.Active || EndDate is not { } end || end > utcNow) return false;
        Status = SubscriptionStatus.Expired;
        return true;
    }

    /// <summary>
    ///     Applies a status requested by the owner. Only <see cref="SubscriptionStatus.Cancelled" /> is accepted;
    ///     sending the current status is a no-op.
    /// </summary>
    /// <param name="status">The requested status.</param>
    /// <param name="utcNow">Current instant.</param>
    /// <exception cref="InvalidSubscriptionStatusTransitionException">Thrown for any other change.</exception>
    public void ChangeStatus(SubscriptionStatus status, DateTime utcNow)
    {
        ExpireIfDue(utcNow);
        if (status == Status) return;
        if (status != SubscriptionStatus.Cancelled) throw new InvalidSubscriptionStatusTransitionException(Status, status);
        Cancel();
    }

    /// <summary>
    ///     Cancels the subscription (also when another subscription of the user becomes active).
    /// </summary>
    public void Cancel() => Status = SubscriptionStatus.Cancelled;

    /// <summary>
    ///     Checks that a charge for the plan can be made.
    /// </summary>
    /// <param name="plan">The plan of the subscription.</param>
    /// <param name="utcNow">Current instant.</param>
    /// <exception cref="ArgumentException">Thrown when the plan is not the plan of the subscription.</exception>
    /// <exception cref="SubscriptionNotPayableException">Thrown when it is cancelled or the plan is free.</exception>
    public void EnsurePayable(Plan plan, DateTime utcNow)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (plan.Id != PlanId) throw new ArgumentException("The plan is not the plan of the subscription.", nameof(plan));
        ExpireIfDue(utcNow);
        if (Status == SubscriptionStatus.Cancelled)
            throw new SubscriptionNotPayableException("A cancelled subscription cannot be paid.");
        if (plan.IsFree) throw new SubscriptionNotPayableException("The free plan is not charged.");
    }

    /// <summary>
    ///     Activates (or renews) the subscription after an approved payment.
    /// </summary>
    /// <remarks>
    ///     A pending or expired subscription starts a new period now. An active one is extended from its current end date,
    ///     so paying early never loses days.
    /// </remarks>
    /// <param name="plan">The plan of the subscription.</param>
    /// <param name="utcNow">Instant of the approved payment.</param>
    /// <exception cref="SubscriptionNotPayableException">Thrown when it cannot be paid (see <see cref="EnsurePayable" />).</exception>
    public void RegisterApprovedPayment(Plan plan, DateTime utcNow)
    {
        EnsurePayable(plan, utcNow);
        if (Status == SubscriptionStatus.Active && EndDate is { } end)
        {
            EndDate = plan.PeriodEndFrom(end);
            return;
        }

        StartDate = utcNow;
        EndDate = plan.PeriodEndFrom(utcNow);
        Status = SubscriptionStatus.Active;
    }
}
