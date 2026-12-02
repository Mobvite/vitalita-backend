using Microsoft.EntityFrameworkCore;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.AssetManagement.Domain.Repositories;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Vitalita.API.AssetManagement.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="ClinicalAsset" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class ClinicalAssetRepository(AppDbContext context)
    : BaseRepository<ClinicalAsset>(context), IClinicalAssetRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ClinicalAsset>> FindByOlderAdultIdAsync(int olderAdultId,
        AssetType? assetType = null, CancellationToken cancellationToken = default)
    {
        return await Filtered(assetType).Where(asset => asset.OlderAdultId == olderAdultId)
            .OrderBy(asset => asset.Id).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ClinicalAsset>> FindAllAsync(AssetType? assetType = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(assetType).OrderBy(asset => asset.Id).ToListAsync(cancellationToken);
    }

    private IQueryable<ClinicalAsset> Filtered(AssetType? assetType)
    {
        var assets = Context.Set<ClinicalAsset>().AsQueryable();
        return assetType is { } value ? assets.Where(asset => asset.AssetType == value) : assets;
    }
}
