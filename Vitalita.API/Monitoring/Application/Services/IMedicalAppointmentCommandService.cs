using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Services;

/// <summary>
///     Command service of the <see cref="MedicalAppointment" /> aggregate.
/// </summary>
public interface IMedicalAppointmentCommandService
{
    /// <summary>
    ///     Registers a medical appointment.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created record or the error.</returns>
    Task<Result<MedicalAppointment, MedicalAppointmentCommandError>> Handle(CreateMedicalAppointmentCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Replaces a medical appointment (also to complete or cancel it).
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated record or the error.</returns>
    Task<Result<MedicalAppointment, MedicalAppointmentCommandError>> Handle(UpdateMedicalAppointmentCommand command,
        CancellationToken cancellationToken = default);
}
