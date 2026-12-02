using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Repositories;

namespace Vitalita.API.AssetManagement.Domain.Repositories;

/// <summary>
///     Repository contract for the <see cref="ClinicalAsset" /> aggregate.
/// </summary>
public interface IClinicalAssetRepository : IBaseRepository<ClinicalAsset>
{
    /// <summary>
    ///     Lists the stored files of an older adult.
    /// </summary>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="assetType">Optional filter by type.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The files, ordered by identifier.</returns>
    Task<IReadOnlyList<ClinicalAsset>> FindByOlderAdultIdAsync(int olderAdultId, AssetType? assetType = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Lists every stored file.
    /// </summary>
    /// <param name="assetType">Optional filter by type.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The files, ordered by identifier.</returns>
    Task<IReadOnlyList<ClinicalAsset>> FindAllAsync(AssetType? assetType = null,
        CancellationToken cancellationToken = default);
}
