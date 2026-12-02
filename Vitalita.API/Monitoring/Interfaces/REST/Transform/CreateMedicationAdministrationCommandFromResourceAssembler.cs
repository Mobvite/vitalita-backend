using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveMedicationAdministrationResource" /> into a <see cref="CreateMedicationAdministrationCommand" />.
/// </summary>
public static class CreateMedicationAdministrationCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static CreateMedicationAdministrationCommand ToCommandFromResource(Requester requester,
        SaveMedicationAdministrationResource resource) =>
        new(requester, resource.OlderAdultId!.Value, resource.MedicationId!.Value,
            MedicationAdministrationDataFromResourceAssembler.ToDataFromResource(resource));
}
