using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Application.Internal.Policies;
using Vitalita.API.Monitoring.Application.Services;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Queries;
using Vitalita.API.Monitoring.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="CareActivity" /> queries.
/// </summary>
/// <remarks>
///     Reads need the caregiver in charge or a family member with an active access (administrators read
///     everything). An older adult the requester cannot read, or that does not exist, is <c>Forbidden</c>.
/// </remarks>
/// <param name="careActivityRepository">CareActivity repository.</param>
/// <param name="accessPolicy">Access rules for the records of an older adult.</param>
public class CareActivityQueryService(
    ICareActivityRepository careActivityRepository,
    OlderAdultAccessPolicy accessPolicy)
    : ICareActivityQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<CareActivity>, MonitoringQueryError>> Handle(GetAllCareActivitiesQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin) return ListFailure(MonitoringQueryError.Forbidden);
        return ListSuccess(await careActivityRepository.FindAllAsync(query.ActivityType, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<CareActivity>, MonitoringQueryError>> Handle(
        GetCareActivitiesByOlderAdultIdQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!await accessPolicy.CanReadAsync(query.Requester, query.OlderAdultId, cancellationToken))
            return ListFailure(MonitoringQueryError.Forbidden);
        return ListSuccess(
            await careActivityRepository.FindByOlderAdultIdAsync(query.OlderAdultId, query.ActivityType,
                cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<CareActivity, MonitoringQueryError>> Handle(GetCareActivityByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var record = await careActivityRepository.FindByIdAsync(query.Id, cancellationToken);
        if (record is null) return new Result<CareActivity,
            MonitoringQueryError>.Failure(MonitoringQueryError.NotFound);
        return await accessPolicy.CanReadAsync(query.Requester, record.OlderAdultId, cancellationToken)
            ? new Result<CareActivity, MonitoringQueryError>.Success(record)
            : new Result<CareActivity, MonitoringQueryError>.Failure(MonitoringQueryError.Forbidden);
    }

    private static Result<IReadOnlyList<CareActivity>, MonitoringQueryError>
        ListSuccess(IReadOnlyList<CareActivity> records) =>
        new Result<IReadOnlyList<CareActivity>, MonitoringQueryError>.Success(records);

    private static Result<IReadOnlyList<CareActivity>, MonitoringQueryError> ListFailure(MonitoringQueryError error) =>
        new Result<IReadOnlyList<CareActivity>, MonitoringQueryError>.Failure(error);
}
