using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="ClinicalAsset" /> into a <see cref="ClinicalAssetResource" />.
/// </summary>
public static class ClinicalAssetResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity into its resource.
    /// </summary>
    /// <param name="entity">The clinical asset.</param>
    /// <returns>The resource.</returns>
    public static ClinicalAssetResource ToResourceFromEntity(ClinicalAsset entity) =>
        new(entity.Id, entity.OlderAdultId, entity.FileName, entity.StorageUrl, entity.ContentType,
            entity.AssetType, entity.UploadedAt, entity.UploadedByUserId);
}
