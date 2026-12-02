using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Application.Internal.Policies;
using Vitalita.API.Monitoring.Application.Services;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Queries;
using Vitalita.API.Monitoring.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="MedicalAppointment" /> queries.
/// </summary>
/// <remarks>
///     Reads need the caregiver in charge or a family member with an active access (administrators read
///     everything). An older adult the requester cannot read, or that does not exist, is <c>Forbidden</c>.
/// </remarks>
/// <param name="appointmentRepository">MedicalAppointment repository.</param>
/// <param name="accessPolicy">Access rules for the records of an older adult.</param>
public class MedicalAppointmentQueryService(
    IMedicalAppointmentRepository appointmentRepository,
    OlderAdultAccessPolicy accessPolicy)
    : IMedicalAppointmentQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<MedicalAppointment>,
        MonitoringQueryError>> Handle(GetAllMedicalAppointmentsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin) return ListFailure(MonitoringQueryError.Forbidden);
        return ListSuccess(await appointmentRepository.FindAllAsync(query.Status, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<MedicalAppointment>, MonitoringQueryError>> Handle(
        GetMedicalAppointmentsByOlderAdultIdQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!await accessPolicy.CanReadAsync(query.Requester, query.OlderAdultId, cancellationToken))
            return ListFailure(MonitoringQueryError.Forbidden);
        return ListSuccess(
            await appointmentRepository.FindByOlderAdultIdAsync(query.OlderAdultId, query.Status, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<MedicalAppointment, MonitoringQueryError>> Handle(GetMedicalAppointmentByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var record = await appointmentRepository.FindByIdAsync(query.Id, cancellationToken);
        if (record is null) return new Result<MedicalAppointment,
            MonitoringQueryError>.Failure(MonitoringQueryError.NotFound);
        return await accessPolicy.CanReadAsync(query.Requester, record.OlderAdultId, cancellationToken)
            ? new Result<MedicalAppointment, MonitoringQueryError>.Success(record)
            : new Result<MedicalAppointment, MonitoringQueryError>.Failure(MonitoringQueryError.Forbidden);
    }

    private static Result<IReadOnlyList<MedicalAppointment>, MonitoringQueryError>
        ListSuccess(IReadOnlyList<MedicalAppointment> records) =>
        new Result<IReadOnlyList<MedicalAppointment>, MonitoringQueryError>.Success(records);

    private static Result<IReadOnlyList<MedicalAppointment>,
        MonitoringQueryError> ListFailure(MonitoringQueryError error) =>
        new Result<IReadOnlyList<MedicalAppointment>, MonitoringQueryError>.Failure(error);
}
