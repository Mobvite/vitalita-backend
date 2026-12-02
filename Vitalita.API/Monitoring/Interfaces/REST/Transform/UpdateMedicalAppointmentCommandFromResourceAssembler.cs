using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveMedicalAppointmentResource" /> into a <see cref="UpdateMedicalAppointmentCommand" />.
/// </summary>
public static class UpdateMedicalAppointmentCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="id">Record identifier (from the route).</param>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static UpdateMedicalAppointmentCommand ToCommandFromResource(int id, Requester requester,
        SaveMedicalAppointmentResource resource) =>
        new(id, requester, resource.OlderAdultId!.Value,
            MedicalAppointmentDataFromResourceAssembler.ToDataFromResource(resource));
}
