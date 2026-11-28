using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="Plan" /> into a <see cref="PlanResource" />.
/// </summary>
public static class PlanResourceFromEntityAssembler
{
    /// <summary>Converts the entity into its resource.</summary>
    public static PlanResource ToResourceFromEntity(Plan entity) =>
        new(entity.Id, entity.Name, entity.Type, entity.Price, entity.BillingPeriod, entity.MaxOlderAdults,
            entity.MaxFamilyMembers, entity.MaxStorageMb, entity.PdfExport, entity.EmailReminders, entity.Active);
}
