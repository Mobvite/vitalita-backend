using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveMedicalAppointmentResource" /> into a <see cref="CreateMedicalAppointmentCommand" />.
/// </summary>
public static class CreateMedicalAppointmentCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static CreateMedicalAppointmentCommand ToCommandFromResource(Requester requester,
        SaveMedicalAppointmentResource resource) =>
        new(requester, resource.OlderAdultId!.Value,
            MedicalAppointmentDataFromResourceAssembler.ToDataFromResource(resource));
}
