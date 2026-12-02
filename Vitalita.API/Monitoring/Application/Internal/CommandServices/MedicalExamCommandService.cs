using Microsoft.EntityFrameworkCore;
using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Application.Internal.Policies;
using Vitalita.API.Monitoring.Application.Services;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Domain.Model.Exceptions;
using Vitalita.API.Monitoring.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.Monitoring.Application.Internal.CommandServices;

/// <summary>
///     Application service that handles the <see cref="MedicalExam" /> commands (US18).
/// </summary>
/// <remarks>
///     Only the caregiver in charge (or an administrator) registers and edits exams. A completed exam
///     needs its result summary and does not go back to pending.
/// </remarks>
/// <param name="examRepository">Medical exam repository.</param>
/// <param name="accessPolicy">Access rules for the records of an older adult.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class MedicalExamCommandService(
    IMedicalExamRepository examRepository,
    OlderAdultAccessPolicy accessPolicy,
    IUnitOfWork unitOfWork,
    ILogger<MedicalExamCommandService> logger)
    : IMedicalExamCommandService
{
    /// <inheritdoc />
    public async Task<Result<MedicalExam, MedicalExamCommandError>> Handle(CreateMedicalExamCommand command,
        CancellationToken cancellationToken = default)
    {
        switch (await accessPolicy.CheckNewRecordAsync(command.Requester, command.OlderAdultId, cancellationToken))
        {
            case NewRecordAccess.Forbidden: return Fail(MedicalExamCommandError.Forbidden);
            case NewRecordAccess.OlderAdultNotFound: return Fail(MedicalExamCommandError.OlderAdultNotFound);
        }

        MedicalExam exam;
        try
        {
            exam = new MedicalExam(command.OlderAdultId, command.Data);
        }
        catch (ResultSummaryRequiredException)
        {
            return Fail(MedicalExamCommandError.ResultSummaryRequired);
        }

        try
        {
            await examRepository.AddAsync(exam, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Medical exam {RecordId} registered for older adult {OlderAdultId}", exam.Id,
                exam.OlderAdultId);
            return new Result<MedicalExam, MedicalExamCommandError>.Success(exam);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while registering a medical exam");
            return Fail(MedicalExamCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<MedicalExam, MedicalExamCommandError>> Handle(UpdateMedicalExamCommand command,
        CancellationToken cancellationToken = default)
    {
        var exam = await examRepository.FindByIdAsync(command.Id, cancellationToken);
        if (exam is null) return Fail(MedicalExamCommandError.NotFound);
        if (!await accessPolicy.CanWriteAsync(command.Requester, exam.OlderAdultId, cancellationToken))
            return Fail(MedicalExamCommandError.Forbidden);

        try
        {
            exam.Update(command.OlderAdultId, command.Data);
        }
        catch (OlderAdultChangeNotAllowedException)
        {
            return Fail(MedicalExamCommandError.OlderAdultChangeNotAllowed);
        }
        catch (StatusTransitionNotAllowedException)
        {
            return Fail(MedicalExamCommandError.StatusTransitionNotAllowed);
        }
        catch (ResultSummaryRequiredException)
        {
            return Fail(MedicalExamCommandError.ResultSummaryRequired);
        }

        try
        {
            examRepository.Update(exam);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<MedicalExam, MedicalExamCommandError>.Success(exam);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating medical exam {RecordId}", command.Id);
            return Fail(MedicalExamCommandError.UnexpectedError);
        }
    }

    private static Result<MedicalExam, MedicalExamCommandError> Fail(MedicalExamCommandError error) =>
        new Result<MedicalExam, MedicalExamCommandError>.Failure(error);
}
