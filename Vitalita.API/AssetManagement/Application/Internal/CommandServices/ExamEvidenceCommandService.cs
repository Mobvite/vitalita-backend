using Microsoft.EntityFrameworkCore;
using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Application.Internal.Policies;
using Vitalita.API.AssetManagement.Application.Services;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.AssetManagement.Domain.Model.Exceptions;
using Vitalita.API.AssetManagement.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Repositories;
using Vitalita.API.AssetManagement.Application.Internal.OutboundServices;

namespace Vitalita.API.AssetManagement.Application.Internal.CommandServices;

/// <summary>
///     Application service that handles the <see cref="ExamEvidence" /> commands (US19, TS06).
/// </summary>
/// <remarks>
///     Only the caregiver in charge of the older adult of the exam (or an administrator) links files. The exam comes
///     from Monitoring (through its ACL) and the file must belong to the same older adult.
/// </remarks>
/// <param name="evidenceRepository">Exam evidence repository.</param>
/// <param name="assetRepository">Clinical asset repository.</param>
/// <param name="monitoringService">Outbound service to the Monitoring context.</param>
/// <param name="accessPolicy">Access rules for the files of an older adult.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class ExamEvidenceCommandService(
    IExamEvidenceRepository evidenceRepository,
    IClinicalAssetRepository assetRepository,
    IExternalMonitoringService monitoringService,
    AssetAccessPolicy accessPolicy,
    IUnitOfWork unitOfWork,
    ILogger<ExamEvidenceCommandService> logger)
    : IExamEvidenceCommandService
{
    /// <inheritdoc />
    public async Task<Result<ExamEvidence, ExamEvidenceCommandError>> Handle(CreateExamEvidenceCommand command,
        CancellationToken cancellationToken = default)
    {
        var olderAdultId = await monitoringService.GetExamOlderAdultIdAsync(command.ExamId, cancellationToken);
        if (olderAdultId is null)
            return Fail(command.Requester.IsAdmin
                ? ExamEvidenceCommandError.ExamNotFound
                : ExamEvidenceCommandError.Forbidden);
        if (!await accessPolicy.CanWriteAsync(command.Requester, olderAdultId.Value, cancellationToken))
            return Fail(ExamEvidenceCommandError.Forbidden);

        var asset = await assetRepository.FindByIdAsync(command.AssetId, cancellationToken);
        if (asset is null || asset.OlderAdultId != olderAdultId.Value)
            return Fail(ExamEvidenceCommandError.AssetNotFound);
        if (await evidenceRepository.ExistsByExamIdAndAssetIdAsync(command.ExamId, command.AssetId, cancellationToken))
            return Fail(ExamEvidenceCommandError.DuplicateEvidence);

        var evidence = new ExamEvidence(command.ExamId, command.AssetId, olderAdultId.Value, command.Description);
        try
        {
            await evidenceRepository.AddAsync(evidence, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Evidence {EvidenceId} linked to exam {ExamId}", evidence.Id, evidence.ExamId);
            return new Result<ExamEvidence, ExamEvidenceCommandError>.Success(evidence);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while linking an evidence");
            return Fail(ExamEvidenceCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<ExamEvidence, ExamEvidenceCommandError>> Handle(UpdateExamEvidenceCommand command,
        CancellationToken cancellationToken = default)
    {
        var evidence = await evidenceRepository.FindByIdAsync(command.Id, cancellationToken);
        if (evidence is null) return Fail(ExamEvidenceCommandError.NotFound);
        if (!await accessPolicy.CanWriteAsync(command.Requester, evidence.OlderAdultId, cancellationToken))
            return Fail(ExamEvidenceCommandError.Forbidden);

        try
        {
            evidence.Update(command.ExamId, command.AssetId, command.Description);
        }
        catch (EvidenceLinkChangeNotAllowedException)
        {
            return Fail(ExamEvidenceCommandError.LinkChangeNotAllowed);
        }

        try
        {
            evidenceRepository.Update(evidence);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<ExamEvidence, ExamEvidenceCommandError>.Success(evidence);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating evidence {EvidenceId}", command.Id);
            return Fail(ExamEvidenceCommandError.UnexpectedError);
        }
    }

    private static Result<ExamEvidence, ExamEvidenceCommandError> Fail(ExamEvidenceCommandError error) =>
        new Result<ExamEvidence, ExamEvidenceCommandError>.Failure(error);
}
