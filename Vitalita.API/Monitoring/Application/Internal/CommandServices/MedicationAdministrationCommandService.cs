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
///     Application service that handles the <see cref="MedicationAdministration" /> commands (US15).
/// </summary>
/// <remarks>
///     Only the caregiver in charge (or an administrator) records doses; the author comes from the token. The
///     medication must belong to the same older adult, and the same dose (medication, scheduled time and Peru day)
///     cannot be registered twice.
/// </remarks>
/// <param name="administrationRepository">Medication administration repository.</param>
/// <param name="medicationRepository">Medication repository.</param>
/// <param name="accessPolicy">Access rules for the records of an older adult.</param>
/// <param name="clock">Clock.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class MedicationAdministrationCommandService(
    IMedicationAdministrationRepository administrationRepository,
    IMedicationRepository medicationRepository,
    OlderAdultAccessPolicy accessPolicy,
    IClock clock,
    IUnitOfWork unitOfWork,
    ILogger<MedicationAdministrationCommandService> logger)
    : IMedicationAdministrationCommandService
{
    /// <inheritdoc />
    public async Task<Result<MedicationAdministration, MedicationAdministrationCommandError>> Handle(
        CreateMedicationAdministrationCommand command, CancellationToken cancellationToken = default)
    {
        switch (await accessPolicy.CheckNewRecordAsync(command.Requester, command.OlderAdultId, cancellationToken))
        {
            case NewRecordAccess.Forbidden: return Fail(MedicationAdministrationCommandError.Forbidden);
            case NewRecordAccess.OlderAdultNotFound:
                return Fail(MedicationAdministrationCommandError.OlderAdultNotFound);
        }

        var medication = await medicationRepository.FindByIdAsync(command.MedicationId, cancellationToken);
        if (medication is null || medication.OlderAdultId != command.OlderAdultId)
            return Fail(MedicationAdministrationCommandError.MedicationNotFound);

        MedicationAdministration administration;
        try
        {
            administration = new MedicationAdministration(command.OlderAdultId, command.MedicationId,
                command.Requester.UserId, command.Data, clock.UtcNow);
        }
        catch (InvalidScheduledTimeException)
        {
            return Fail(MedicationAdministrationCommandError.InvalidScheduledTime);
        }
        catch (InstantInFutureException)
        {
            return Fail(MedicationAdministrationCommandError.InstantInFuture);
        }

        if (await IsDuplicateAsync(administration, cancellationToken))
            return Fail(MedicationAdministrationCommandError.DuplicateDose);

        try
        {
            await administrationRepository.AddAsync(administration, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Medication administration {AdministrationId} recorded for older adult {OlderAdultId}",
                administration.Id, administration.OlderAdultId);
            return new Result<MedicationAdministration, MedicationAdministrationCommandError>.Success(administration);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while recording a medication administration");
            return Fail(MedicationAdministrationCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<MedicationAdministration, MedicationAdministrationCommandError>> Handle(
        UpdateMedicationAdministrationCommand command, CancellationToken cancellationToken = default)
    {
        var administration = await administrationRepository.FindByIdAsync(command.Id, cancellationToken);
        if (administration is null) return Fail(MedicationAdministrationCommandError.NotFound);
        if (!await accessPolicy.CanWriteAsync(command.Requester, administration.OlderAdultId, cancellationToken))
            return Fail(MedicationAdministrationCommandError.Forbidden);

        try
        {
            administration.Update(command.OlderAdultId, command.MedicationId, command.Data, clock.UtcNow);
        }
        catch (OlderAdultChangeNotAllowedException)
        {
            return Fail(MedicationAdministrationCommandError.OlderAdultChangeNotAllowed);
        }
        catch (MedicationChangeNotAllowedException)
        {
            return Fail(MedicationAdministrationCommandError.MedicationChangeNotAllowed);
        }
        catch (InvalidScheduledTimeException)
        {
            return Fail(MedicationAdministrationCommandError.InvalidScheduledTime);
        }
        catch (InstantInFutureException)
        {
            return Fail(MedicationAdministrationCommandError.InstantInFuture);
        }

        if (await IsDuplicateAsync(administration, cancellationToken))
            return Fail(MedicationAdministrationCommandError.DuplicateDose);

        try
        {
            administrationRepository.Update(administration);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<MedicationAdministration, MedicationAdministrationCommandError>.Success(administration);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating medication administration {AdministrationId}",
                command.Id);
            return Fail(MedicationAdministrationCommandError.UnexpectedError);
        }
    }

    /// <summary>
    ///     Checks whether another record is the same dose (same medication, scheduled time and Peru day).
    /// </summary>
    private async Task<bool> IsDuplicateAsync(MedicationAdministration administration,
        CancellationToken cancellationToken)
    {
        var (fromUtc, toUtc) = PeruTime.DayRangeUtc(administration.AdministeredOn);
        var doses = await administrationRepository.FindDosesAsync(administration.MedicationId,
            administration.ScheduledTime, fromUtc, toUtc, cancellationToken);
        return doses.Any(dose => !ReferenceEquals(dose, administration) && dose.Id != administration.Id &&
                                 dose.IsSameDoseAs(administration));
    }

    private static Result<MedicationAdministration, MedicationAdministrationCommandError> Fail(
        MedicationAdministrationCommandError error) =>
        new Result<MedicationAdministration, MedicationAdministrationCommandError>.Failure(error);
}
