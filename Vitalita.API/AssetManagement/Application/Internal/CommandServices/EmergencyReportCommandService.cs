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
using Vitalita.API.Shared.Domain.Services;

namespace Vitalita.API.AssetManagement.Application.Internal.CommandServices;

/// <summary>
///     Application service that handles the <see cref="EmergencyReport" /> commands (US37).
/// </summary>
/// <remarks>
///     The caregiver in charge and family members with an active access record the reports they generate (the PDF
///     is built in the browser). Only the author (or an administrator) updates a report.
/// </remarks>
/// <param name="reportRepository">Emergency report repository.</param>
/// <param name="accessPolicy">Access rules for the files of an older adult.</param>
/// <param name="clock">Clock.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class EmergencyReportCommandService(
    IEmergencyReportRepository reportRepository,
    AssetAccessPolicy accessPolicy,
    IClock clock,
    IUnitOfWork unitOfWork,
    ILogger<EmergencyReportCommandService> logger)
    : IEmergencyReportCommandService
{
    /// <inheritdoc />
    public async Task<Result<EmergencyReport, EmergencyReportCommandError>> Handle(CreateEmergencyReportCommand command,
        CancellationToken cancellationToken = default)
    {
        switch (await accessPolicy.CheckNewRecordAsync(command.Requester, command.OlderAdultId, readersAllowed: true,
                    cancellationToken: cancellationToken))
        {
            case NewAssetRecordAccess.Forbidden: return Fail(EmergencyReportCommandError.Forbidden);
            case NewAssetRecordAccess.OlderAdultNotFound: return Fail(EmergencyReportCommandError.OlderAdultNotFound);
        }

        EmergencyReport report;
        try
        {
            report = new EmergencyReport(command.OlderAdultId, command.Requester.UserId, command.Status,
                command.FileUrl, clock.UtcNow);
        }
        catch (InvalidStorageUrlException)
        {
            return Fail(EmergencyReportCommandError.InvalidFileUrl);
        }

        try
        {
            await reportRepository.AddAsync(report, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Emergency report {ReportId} recorded for older adult {OlderAdultId}", report.Id,
                report.OlderAdultId);
            return new Result<EmergencyReport, EmergencyReportCommandError>.Success(report);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while recording an emergency report");
            return Fail(EmergencyReportCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<EmergencyReport, EmergencyReportCommandError>> Handle(UpdateEmergencyReportCommand command,
        CancellationToken cancellationToken = default)
    {
        var report = await reportRepository.FindByIdAsync(command.Id, cancellationToken);
        if (report is null) return Fail(EmergencyReportCommandError.NotFound);
        var isAuthor = report.GeneratedByUserId == command.Requester.UserId &&
                       await accessPolicy.CanReadAsync(command.Requester, report.OlderAdultId, cancellationToken);
        if (!command.Requester.IsAdmin && !isAuthor) return Fail(EmergencyReportCommandError.Forbidden);

        try
        {
            report.Update(command.OlderAdultId, command.Status, command.FileUrl);
        }
        catch (OlderAdultChangeNotAllowedException)
        {
            return Fail(EmergencyReportCommandError.OlderAdultChangeNotAllowed);
        }
        catch (EmergencyReportStatusTransitionNotAllowedException)
        {
            return Fail(EmergencyReportCommandError.StatusTransitionNotAllowed);
        }
        catch (InvalidStorageUrlException)
        {
            return Fail(EmergencyReportCommandError.InvalidFileUrl);
        }

        try
        {
            reportRepository.Update(report);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<EmergencyReport, EmergencyReportCommandError>.Success(report);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating emergency report {ReportId}", command.Id);
            return Fail(EmergencyReportCommandError.UnexpectedError);
        }
    }

    private static Result<EmergencyReport, EmergencyReportCommandError> Fail(EmergencyReportCommandError error) =>
        new Result<EmergencyReport, EmergencyReportCommandError>.Failure(error);
}
