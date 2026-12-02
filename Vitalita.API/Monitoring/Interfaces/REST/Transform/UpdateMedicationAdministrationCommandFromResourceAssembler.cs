using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveMedicationAdministrationResource" /> into a <see cref="UpdateMedicationAdministrationCommand" />.
/// </summary>
public static class UpdateMedicationAdministrationCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="id">Record identifier (from the route).</param>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static UpdateMedicationAdministrationCommand ToCommandFromResource(int id, Requester requester,
        SaveMedicationAdministrationResource resource) =>
        new(id, requester, resource.OlderAdultId!.Value, resource.MedicationId!.Value,
            MedicationAdministrationDataFromResourceAssembler.ToDataFromResource(resource));
}
