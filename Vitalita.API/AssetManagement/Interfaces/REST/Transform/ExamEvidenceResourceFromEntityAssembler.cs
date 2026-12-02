using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="ExamEvidence" /> into a <see cref="ExamEvidenceResource" />.
/// </summary>
public static class ExamEvidenceResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity into its resource.
    /// </summary>
    /// <param name="entity">The evidence.</param>
    /// <returns>The resource.</returns>
    public static ExamEvidenceResource ToResourceFromEntity(ExamEvidence entity) =>
        new(entity.Id, entity.ExamId, entity.AssetId, entity.Description);
}
