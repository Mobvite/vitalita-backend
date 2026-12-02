using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveMedicalExamResource" /> into a <see cref="UpdateMedicalExamCommand" />.
/// </summary>
public static class UpdateMedicalExamCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="id">Record identifier (from the route).</param>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static UpdateMedicalExamCommand ToCommandFromResource(int id, Requester requester,
        SaveMedicalExamResource resource) =>
        new(id, requester, resource.OlderAdultId!.Value,
            MedicalExamDataFromResourceAssembler.ToDataFromResource(resource));
}
