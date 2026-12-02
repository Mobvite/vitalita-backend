using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveExamEvidenceResource" /> into a <see cref="CreateExamEvidenceCommand" />.
/// </summary>
public static class CreateExamEvidenceCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static CreateExamEvidenceCommand ToCommandFromResource(Requester requester,
        SaveExamEvidenceResource resource) =>
        new(requester, resource.ExamId!.Value, resource.AssetId!.Value, resource.Description);
}
