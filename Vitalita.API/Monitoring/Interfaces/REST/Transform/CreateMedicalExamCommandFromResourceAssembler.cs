using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveMedicalExamResource" /> into a <see cref="CreateMedicalExamCommand" />.
/// </summary>
public static class CreateMedicalExamCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static CreateMedicalExamCommand ToCommandFromResource(Requester requester,
        SaveMedicalExamResource resource) =>
        new(requester, resource.OlderAdultId!.Value,
            MedicalExamDataFromResourceAssembler.ToDataFromResource(resource));
}
