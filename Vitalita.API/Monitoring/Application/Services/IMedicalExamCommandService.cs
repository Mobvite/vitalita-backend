using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Services;

/// <summary>
///     Command service of the <see cref="MedicalExam" /> aggregate.
/// </summary>
public interface IMedicalExamCommandService
{
    /// <summary>
    ///     Registers a medical exam.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created record or the error.</returns>
    Task<Result<MedicalExam, MedicalExamCommandError>> Handle(CreateMedicalExamCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Replaces a medical exam (also to register its result).
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated record or the error.</returns>
    Task<Result<MedicalExam, MedicalExamCommandError>> Handle(UpdateMedicalExamCommand command,
        CancellationToken cancellationToken = default);
}
