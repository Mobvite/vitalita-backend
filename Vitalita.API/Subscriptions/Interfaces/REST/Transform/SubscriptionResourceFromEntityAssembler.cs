using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="Subscription" /> into a <see cref="SubscriptionResource" />.
/// </summary>
public static class SubscriptionResourceFromEntityAssembler
{
    /// <summary>Converts the entity into its resource.</summary>
    public static SubscriptionResource ToResourceFromEntity(Subscription entity) =>
        new(entity.Id, entity.UserId, entity.PlanId, entity.StartDate, entity.EndDate, entity.Status);
}
