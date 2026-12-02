using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveClinicalAssetResource" /> into the <see cref="ClinicalAssetData" /> shared by the create and update commands.
/// </summary>
public static class ClinicalAssetDataFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the file metadata.
    /// </summary>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The data.</returns>
    public static ClinicalAssetData ToDataFromResource(SaveClinicalAssetResource resource) =>
        new(resource.FileName, resource.StorageUrl, resource.ContentType,
            Enum.Parse<AssetType>(resource.AssetType));
}
