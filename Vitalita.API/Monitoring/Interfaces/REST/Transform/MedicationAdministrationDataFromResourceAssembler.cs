using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveMedicationAdministrationResource" /> into the <see cref="MedicationAdministrationData" /> shared by the create and
///     update commands.
/// </summary>
public static class MedicationAdministrationDataFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the record data.
    /// </summary>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The data.</returns>
    public static MedicationAdministrationData ToDataFromResource(SaveMedicationAdministrationResource resource) =>
        new(resource.ScheduledTime, resource.AdministeredAt!.Value, resource.DosageGiven,
            Enum.Parse<AdministrationStatus>(resource.Status));
}
