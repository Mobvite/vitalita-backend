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
using Vitalita.API.Shared.Domain.Services;

namespace Vitalita.API.Monitoring.Application.Internal.CommandServices;

/// <summary>
///     Application service that handles the <see cref="CareActivity" /> commands (US20).
/// </summary>
/// <remarks>
///     Only the caregiver in charge (or an administrator) records activities; the author comes from the
///     token and is kept on updates.
/// </remarks>
/// <param name="careActivityRepository">Care activity repository.</param>
/// <param name="accessPolicy">Access rules for the records of an older adult.</param>
/// <param name="clock">Clock.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class CareActivityCommandService(
    ICareActivityRepository careActivityRepository,
    OlderAdultAccessPolicy accessPolicy,
    IClock clock,
    IUnitOfWork unitOfWork,
    ILogger<CareActivityCommandService> logger)
    : ICareActivityCommandService
{
    /// <inheritdoc />
    public async Task<Result<CareActivity, CareActivityCommandError>> Handle(CreateCareActivityCommand command,
        CancellationToken cancellationToken = default)
    {
        switch (await accessPolicy.CheckNewRecordAsync(command.Requester, command.OlderAdultId, cancellationToken))
        {
            case NewRecordAccess.Forbidden: return Fail(CareActivityCommandError.Forbidden);
            case NewRecordAccess.OlderAdultNotFound: return Fail(CareActivityCommandError.OlderAdultNotFound);
        }

        CareActivity activity;
        try
        {
            activity = new CareActivity(command.OlderAdultId, command.Requester.UserId, command.Data, clock.UtcNow);
        }
        catch (InstantInFutureException)
        {
            return Fail(CareActivityCommandError.InstantInFuture);
        }

        try
        {
            await careActivityRepository.AddAsync(activity, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Care activity {RecordId} recorded for older adult {OlderAdultId}", activity.Id,
                activity.OlderAdultId);
            return new Result<CareActivity, CareActivityCommandError>.Success(activity);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while recording a care activity");
            return Fail(CareActivityCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<CareActivity, CareActivityCommandError>> Handle(UpdateCareActivityCommand command,
        CancellationToken cancellationToken = default)
    {
        var activity = await careActivityRepository.FindByIdAsync(command.Id, cancellationToken);
        if (activity is null) return Fail(CareActivityCommandError.NotFound);
        if (!await accessPolicy.CanWriteAsync(command.Requester, activity.OlderAdultId, cancellationToken))
            return Fail(CareActivityCommandError.Forbidden);

        try
        {
            activity.Update(command.OlderAdultId, command.Data, clock.UtcNow);
        }
        catch (OlderAdultChangeNotAllowedException)
        {
            return Fail(CareActivityCommandError.OlderAdultChangeNotAllowed);
        }
        catch (InstantInFutureException)
        {
            return Fail(CareActivityCommandError.InstantInFuture);
        }

        try
        {
            careActivityRepository.Update(activity);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<CareActivity, CareActivityCommandError>.Success(activity);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating care activity {RecordId}", command.Id);
            return Fail(CareActivityCommandError.UnexpectedError);
        }
    }

    private static Result<CareActivity, CareActivityCommandError> Fail(CareActivityCommandError error) =>
        new Result<CareActivity, CareActivityCommandError>.Failure(error);
}
