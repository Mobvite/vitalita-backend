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
///     Application service that handles the <see cref="MedicalAppointment" /> commands (US16, US17).
/// </summary>
/// <remarks>
///     Only the caregiver in charge (or an administrator) registers and edits appointments. There is no
///     delete: an appointment is cancelled with an update. Completed and cancelled appointments keep their
///     status.
/// </remarks>
/// <param name="appointmentRepository">Medical appointment repository.</param>
/// <param name="accessPolicy">Access rules for the records of an older adult.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class MedicalAppointmentCommandService(
    IMedicalAppointmentRepository appointmentRepository,
    OlderAdultAccessPolicy accessPolicy,
    IUnitOfWork unitOfWork,
    ILogger<MedicalAppointmentCommandService> logger)
    : IMedicalAppointmentCommandService
{
    /// <inheritdoc />
    public async Task<Result<MedicalAppointment,
        MedicalAppointmentCommandError>> Handle(CreateMedicalAppointmentCommand command,
        CancellationToken cancellationToken = default)
    {
        switch (await accessPolicy.CheckNewRecordAsync(command.Requester, command.OlderAdultId, cancellationToken))
        {
            case NewRecordAccess.Forbidden: return Fail(MedicalAppointmentCommandError.Forbidden);
            case NewRecordAccess.OlderAdultNotFound: return Fail(MedicalAppointmentCommandError.OlderAdultNotFound);
        }

        var appointment = new MedicalAppointment(command.OlderAdultId, command.Data);

        try
        {
            await appointmentRepository.AddAsync(appointment, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Medical appointment {RecordId} registered for older adult {OlderAdultId}",
                appointment.Id,
                appointment.OlderAdultId);
            return new Result<MedicalAppointment, MedicalAppointmentCommandError>.Success(appointment);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while registering a medical appointment");
            return Fail(MedicalAppointmentCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<MedicalAppointment,
        MedicalAppointmentCommandError>> Handle(UpdateMedicalAppointmentCommand command,
        CancellationToken cancellationToken = default)
    {
        var appointment = await appointmentRepository.FindByIdAsync(command.Id, cancellationToken);
        if (appointment is null) return Fail(MedicalAppointmentCommandError.NotFound);
        if (!await accessPolicy.CanWriteAsync(command.Requester, appointment.OlderAdultId, cancellationToken))
            return Fail(MedicalAppointmentCommandError.Forbidden);

        try
        {
            appointment.Update(command.OlderAdultId, command.Data);
        }
        catch (OlderAdultChangeNotAllowedException)
        {
            return Fail(MedicalAppointmentCommandError.OlderAdultChangeNotAllowed);
        }
        catch (StatusTransitionNotAllowedException)
        {
            return Fail(MedicalAppointmentCommandError.StatusTransitionNotAllowed);
        }

        try
        {
            appointmentRepository.Update(appointment);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<MedicalAppointment, MedicalAppointmentCommandError>.Success(appointment);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating medical appointment {RecordId}", command.Id);
            return Fail(MedicalAppointmentCommandError.UnexpectedError);
        }
    }

    private static Result<MedicalAppointment,
        MedicalAppointmentCommandError> Fail(MedicalAppointmentCommandError error) =>
        new Result<MedicalAppointment, MedicalAppointmentCommandError>.Failure(error);
}
