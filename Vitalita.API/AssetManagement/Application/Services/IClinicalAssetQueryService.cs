using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Queries;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.AssetManagement.Application.Services;

/// <summary>
///     Query service of the <see cref="ClinicalAsset" /> aggregate.
/// </summary>
public interface IClinicalAssetQueryService
{
    /// <summary>
    ///     Lists every record (administrators only).
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records or the error.</returns>
    Task<Result<IReadOnlyList<ClinicalAsset>, AssetManagementQueryError>> Handle(GetAllClinicalAssetsQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists the files of an older adult.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The records or the error.</returns>
    Task<Result<IReadOnlyList<ClinicalAsset>,
        AssetManagementQueryError>> Handle(GetClinicalAssetsByOlderAdultIdQuery query,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets a record by identifier.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The record or the error.</returns>
    Task<Result<ClinicalAsset, AssetManagementQueryError>> Handle(GetClinicalAssetByIdQuery query,
        CancellationToken cancellationToken = default);
}
