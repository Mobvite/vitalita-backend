using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Resources;

/// <summary>
///     Subscription of a user to a plan.
/// </summary>
/// <param name="Id">Subscription identifier.</param>
/// <param name="UserId">Owner user.</param>
/// <param name="PlanId">Contracted plan.</param>
/// <param name="StartDate">Start of the subscription or of the current paid period (UTC).</param>
/// <param name="EndDate">End of the paid period (UTC); <c>null</c> for the free plan and while pending.</param>
/// <param name="Status">Pending, Active, Cancelled or Expired.</param>
public record SubscriptionResource(
    int Id,
    int UserId,
    int PlanId,
    DateTime StartDate,
    DateTime? EndDate,
    SubscriptionStatus Status);
