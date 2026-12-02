using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveMedicalExamResource" /> into the <see cref="MedicalExamData" /> shared by the create and
///     update commands.
/// </summary>
public static class MedicalExamDataFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the record data.
    /// </summary>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The data.</returns>
    public static MedicalExamData ToDataFromResource(SaveMedicalExamResource resource) =>
        new(resource.ExamType, Enum.Parse<ExamCategory>(resource.Category), resource.PerformedAt!.Value,
            resource.ResultSummary, Enum.Parse<ExamStatus>(resource.Status));
}
