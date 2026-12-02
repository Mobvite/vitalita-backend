using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Resources;

/// <summary>
///     Stored file of an older adult.
/// </summary>
/// <param name="Id">Clinical asset identifier.</param>
/// <param name="OlderAdultId">Older adult owner of the file.</param>
/// <param name="FileName">Original file name.</param>
/// <param name="StorageUrl">The <c>https://res.cloudinary.com</c> URL of the file.</param>
/// <param name="ContentType">MIME type.</param>
/// <param name="AssetType">Type of the file.</param>
/// <param name="UploadedAt">UTC instant when it was registered (set by the server).</param>
/// <param name="UploadedByUserId">IAM user that registered it (from the token).</param>
public record ClinicalAssetResource(
    int Id,
    int OlderAdultId,
    string FileName,
    string StorageUrl,
    string ContentType,
    AssetType AssetType,
    DateTime UploadedAt,
    int UploadedByUserId);
