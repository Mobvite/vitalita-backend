using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="Payment" /> into a <see cref="PaymentResource" />.
/// </summary>
public static class PaymentResourceFromEntityAssembler
{
    /// <summary>Converts the entity into its resource.</summary>
    public static PaymentResource ToResourceFromEntity(Payment entity) =>
        new(entity.Id, entity.SubscriptionId, entity.Amount, entity.PaymentMethod, entity.TransactionId, entity.Status,
            entity.PaidAt);
}
