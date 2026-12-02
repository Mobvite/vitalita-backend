using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="MedicalExam" /> into a <see cref="MedicalExamResource" />.
/// </summary>
public static class MedicalExamResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity into its resource.
    /// </summary>
    /// <param name="entity">The medical exam.</param>
    /// <returns>The resource.</returns>
    public static MedicalExamResource ToResourceFromEntity(MedicalExam entity) =>
        new(entity.Id, entity.OlderAdultId, entity.ExamType, entity.Category, entity.PerformedAt,
            entity.ResultSummary, entity.Status);
}
