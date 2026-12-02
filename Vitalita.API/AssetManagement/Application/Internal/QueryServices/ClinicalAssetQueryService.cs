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
///     Application service that handles the <see cref="ClinicalAsset" /> queries.
/// </summary>
/// <remarks>
///     Reads need the caregiver in charge or a family member with an active access (administrators read
///     everything). An older adult the requester cannot read, or that does not exist, is <c>Forbidden</c>.
/// </remarks>
/// <param name="assetRepository">Repository of the aggregate.</param>
/// <param name="accessPolicy">Access rules for the files of an older adult.</param>
public class ClinicalAssetQueryService(IClinicalAssetRepository assetRepository, AssetAccessPolicy accessPolicy)
    : IClinicalAssetQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ClinicalAsset>,
        AssetManagementQueryError>> Handle(GetAllClinicalAssetsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin) return ListFailure(AssetManagementQueryError.Forbidden);
        return ListSuccess(await assetRepository.FindAllAsync(query.AssetType, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ClinicalAsset>, AssetManagementQueryError>> Handle(
        GetClinicalAssetsByOlderAdultIdQuery query, CancellationToken cancellationToken = default)
    {
        if (!await accessPolicy.CanReadAsync(query.Requester, query.OlderAdultId, cancellationToken))
            return ListFailure(AssetManagementQueryError.Forbidden);
        return ListSuccess(await assetRepository.FindByOlderAdultIdAsync(query.OlderAdultId, query.AssetType,
            cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<ClinicalAsset, AssetManagementQueryError>> Handle(GetClinicalAssetByIdQuery query,
        CancellationToken cancellationToken = default) =>
        await ReadableAsync(await assetRepository.FindByIdAsync(query.Id, cancellationToken), query.Requester,
            cancellationToken);

    private static Result<IReadOnlyList<ClinicalAsset>,
        AssetManagementQueryError> ListSuccess(IReadOnlyList<ClinicalAsset> records) =>
        new Result<IReadOnlyList<ClinicalAsset>, AssetManagementQueryError>.Success(records);

    private static Result<IReadOnlyList<ClinicalAsset>,
        AssetManagementQueryError> ListFailure(AssetManagementQueryError error) =>
        new Result<IReadOnlyList<ClinicalAsset>, AssetManagementQueryError>.Failure(error);

    private async Task<Result<ClinicalAsset, AssetManagementQueryError>> ReadableAsync(ClinicalAsset? record,
        Requester requester,
        CancellationToken cancellationToken)
    {
        if (record is null) return new Result<ClinicalAsset,
            AssetManagementQueryError>.Failure(AssetManagementQueryError.NotFound);
        return await accessPolicy.CanReadAsync(requester, record.OlderAdultId, cancellationToken)
            ? new Result<ClinicalAsset, AssetManagementQueryError>.Success(record)
            : new Result<ClinicalAsset, AssetManagementQueryError>.Failure(AssetManagementQueryError.Forbidden);
    }
}
