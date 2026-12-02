using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Application.Internal.Policies;
using Vitalita.API.AssetManagement.Application.Services;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Queries;
using Vitalita.API.AssetManagement.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="EmergencyReport" /> queries.
/// </summary>
/// <remarks>
///     Reads need the caregiver in charge or a family member with an active access (administrators read
///     everything). An older adult the requester cannot read, or that does not exist, is <c>Forbidden</c>.
/// </remarks>
/// <param name="reportRepository">Repository of the aggregate.</param>
/// <param name="accessPolicy">Access rules for the files of an older adult.</param>
public class EmergencyReportQueryService(IEmergencyReportRepository reportRepository, AssetAccessPolicy accessPolicy)
    : IEmergencyReportQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<EmergencyReport>,
        AssetManagementQueryError>> Handle(GetAllEmergencyReportsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin) return ListFailure(AssetManagementQueryError.Forbidden);
        return ListSuccess(await reportRepository.FindAllAsync(query.Status, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<EmergencyReport>, AssetManagementQueryError>> Handle(
        GetEmergencyReportsByOlderAdultIdQuery query, CancellationToken cancellationToken = default)
    {
        if (!await accessPolicy.CanReadAsync(query.Requester, query.OlderAdultId, cancellationToken))
            return ListFailure(AssetManagementQueryError.Forbidden);
        return ListSuccess(await reportRepository.FindByOlderAdultIdAsync(query.OlderAdultId, query.Status,
            cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<EmergencyReport, AssetManagementQueryError>> Handle(GetEmergencyReportByIdQuery query,
        CancellationToken cancellationToken = default) =>
        await ReadableAsync(await reportRepository.FindByIdAsync(query.Id, cancellationToken), query.Requester,
            cancellationToken);

    private static Result<IReadOnlyList<EmergencyReport>,
        AssetManagementQueryError> ListSuccess(IReadOnlyList<EmergencyReport> records) =>
        new Result<IReadOnlyList<EmergencyReport>, AssetManagementQueryError>.Success(records);

    private static Result<IReadOnlyList<EmergencyReport>,
        AssetManagementQueryError> ListFailure(AssetManagementQueryError error) =>
        new Result<IReadOnlyList<EmergencyReport>, AssetManagementQueryError>.Failure(error);

    private async Task<Result<EmergencyReport, AssetManagementQueryError>> ReadableAsync(EmergencyReport? record,
        Requester requester,
        CancellationToken cancellationToken)
    {
        if (record is null) return new Result<EmergencyReport,
            AssetManagementQueryError>.Failure(AssetManagementQueryError.NotFound);
        return await accessPolicy.CanReadAsync(requester, record.OlderAdultId, cancellationToken)
            ? new Result<EmergencyReport, AssetManagementQueryError>.Success(record)
            : new Result<EmergencyReport, AssetManagementQueryError>.Failure(AssetManagementQueryError.Forbidden);
    }
}
