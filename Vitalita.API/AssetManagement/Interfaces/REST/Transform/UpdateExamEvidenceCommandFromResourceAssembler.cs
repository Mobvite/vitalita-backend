using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveExamEvidenceResource" /> into a <see cref="UpdateExamEvidenceCommand" />.
/// </summary>
public static class UpdateExamEvidenceCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="id">Evidence identifier (from the route).</param>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static UpdateExamEvidenceCommand ToCommandFromResource(int id, Requester requester,
        SaveExamEvidenceResource resource) =>
        new(id, requester, resource.ExamId!.Value, resource.AssetId!.Value, resource.Description);
}
