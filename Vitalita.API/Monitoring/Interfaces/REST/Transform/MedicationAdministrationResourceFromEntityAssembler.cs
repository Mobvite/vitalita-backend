using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="MedicationAdministration" /> into a <see cref="MedicationAdministrationResource" />.
/// </summary>
public static class MedicationAdministrationResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity into its resource.
    /// </summary>
    /// <param name="entity">The medication administration.</param>
    /// <returns>The resource.</returns>
    public static MedicationAdministrationResource ToResourceFromEntity(MedicationAdministration entity) =>
        new(entity.Id, entity.MedicationId, entity.OlderAdultId, entity.RecordedByUserId, entity.ScheduledTime,
            entity.AdministeredAt, entity.DosageGiven, entity.Status);
}
