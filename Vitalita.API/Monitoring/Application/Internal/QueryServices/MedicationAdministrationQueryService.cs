using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Application.Internal.Policies;
using Vitalita.API.Monitoring.Application.Services;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Queries;
using Vitalita.API.Monitoring.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="MedicationAdministration" /> queries.
/// </summary>
/// <remarks>
///     Reads need the caregiver in charge or a family member with an active access (administrators read
///     everything). An older adult the requester cannot read, or that does not exist, is <c>Forbidden</c>.
/// </remarks>
/// <param name="administrationRepository">MedicationAdministration repository.</param>
/// <param name="accessPolicy">Access rules for the records of an older adult.</param>
public class MedicationAdministrationQueryService(
    IMedicationAdministrationRepository administrationRepository,
    OlderAdultAccessPolicy accessPolicy)
    : IMedicationAdministrationQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<MedicationAdministration>,
        MonitoringQueryError>> Handle(GetAllMedicationAdministrationsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin) return ListFailure(MonitoringQueryError.Forbidden);
        return ListSuccess(await administrationRepository.FindAllAsync(query.MedicationId, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<MedicationAdministration>, MonitoringQueryError>> Handle(
        GetMedicationAdministrationsByOlderAdultIdQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!await accessPolicy.CanReadAsync(query.Requester, query.OlderAdultId, cancellationToken))
            return ListFailure(MonitoringQueryError.Forbidden);
        return ListSuccess(
            await administrationRepository.FindByOlderAdultIdAsync(query.OlderAdultId, query.MedicationId,
                cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<MedicationAdministration,
        MonitoringQueryError>> Handle(GetMedicationAdministrationByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var record = await administrationRepository.FindByIdAsync(query.Id, cancellationToken);
        if (record is null) return new Result<MedicationAdministration,
            MonitoringQueryError>.Failure(MonitoringQueryError.NotFound);
        return await accessPolicy.CanReadAsync(query.Requester, record.OlderAdultId, cancellationToken)
            ? new Result<MedicationAdministration, MonitoringQueryError>.Success(record)
            : new Result<MedicationAdministration, MonitoringQueryError>.Failure(MonitoringQueryError.Forbidden);
    }

    private static Result<IReadOnlyList<MedicationAdministration>, MonitoringQueryError>
        ListSuccess(IReadOnlyList<MedicationAdministration> records) =>
        new Result<IReadOnlyList<MedicationAdministration>, MonitoringQueryError>.Success(records);

    private static Result<IReadOnlyList<MedicationAdministration>,
        MonitoringQueryError> ListFailure(MonitoringQueryError error) =>
        new Result<IReadOnlyList<MedicationAdministration>, MonitoringQueryError>.Failure(error);
}
