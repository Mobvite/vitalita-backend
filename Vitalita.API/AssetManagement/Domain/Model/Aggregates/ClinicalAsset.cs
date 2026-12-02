using Vitalita.API.AssetManagement.Domain.Model.Exceptions;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model;

namespace Vitalita.API.AssetManagement.Domain.Model.Aggregates;

/// <summary>
///     Clinical asset aggregate root: the metadata of a file of an older adult stored in Cloudinary (US19).
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>The file is uploaded by the browser; the API keeps only its <c>https://res.cloudinary.com</c> URL.</description></item>
///         <item><description>The MIME type is image/jpeg, image/png, image/webp or application/pdf.</description></item>
///         <item><description><see cref="UploadedAt" /> and <see cref="UploadedByUserId" /> are set by the server and never change.</description></item>
///         <item><description>There is no delete and the older adult never changes.</description></item>
///     </list>
/// </remarks>
public class ClinicalAsset : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected ClinicalAsset()
    {
        FileName = StorageUrl = ContentType = string.Empty;
    }

    /// <summary>
    ///     Registers a stored file.
    /// </summary>
    /// <param name="olderAdultId">Older adult owner of the file.</param>
    /// <param name="uploadedByUserId">IAM user that registers it.</param>
    /// <param name="data">The file metadata.</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an identifier is not positive.</exception>
    /// <exception cref="ArgumentException">Thrown when the file name is empty.</exception>
    /// <exception cref="InvalidStorageUrlException">Thrown when the URL is not an https Cloudinary URL.</exception>
    /// <exception cref="UnsupportedContentTypeException">Thrown when the MIME type is not accepted.</exception>
    public ClinicalAsset(int olderAdultId, int uploadedByUserId, ClinicalAssetData data, DateTime utcNow) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olderAdultId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(uploadedByUserId);
        OlderAdultId = olderAdultId;
        UploadedByUserId = uploadedByUserId;
        UploadedAt = utcNow;
        SetData(data);
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the older adult owner of the file.</summary>
    public int OlderAdultId { get; private set; }

    /// <summary>Gets the IAM user that registered the file.</summary>
    public int UploadedByUserId { get; private set; }

    /// <summary>Gets the original file name.</summary>
    public string FileName { get; private set; }

    /// <summary>Gets the <c>https://res.cloudinary.com</c> URL of the file.</summary>
    public string StorageUrl { get; private set; }

    /// <summary>Gets the MIME type of the file.</summary>
    public string ContentType { get; private set; }

    /// <summary>Gets the type of the file.</summary>
    public AssetType AssetType { get; private set; }

    /// <summary>Gets the UTC instant when the file was registered (set by the server).</summary>
    public DateTime UploadedAt { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Replaces the file metadata.
    /// </summary>
    /// <param name="olderAdultId">The older adult sent by the client; it must be the current one.</param>
    /// <param name="data">The new metadata.</param>
    /// <exception cref="OlderAdultChangeNotAllowedException">Thrown when the older adult is another one.</exception>
    /// <exception cref="InvalidStorageUrlException">Thrown when the URL is not an https Cloudinary URL.</exception>
    /// <exception cref="UnsupportedContentTypeException">Thrown when the MIME type is not accepted.</exception>
    public void Update(int olderAdultId, ClinicalAssetData data)
    {
        if (olderAdultId != OlderAdultId) throw new OlderAdultChangeNotAllowedException();
        SetData(data);
    }

    private void SetData(ClinicalAssetData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(data.FileName);
        var contentType = StoredFile.NormalizeContentType(data.ContentType);
        if (!StoredFile.AllowedContentTypes.Contains(contentType)) throw new UnsupportedContentTypeException();
        if (!StoredFile.IsCloudinaryUrl(data.StorageUrl)) throw new InvalidStorageUrlException();
        FileName = data.FileName.Trim();
        StorageUrl = data.StorageUrl.Trim();
        ContentType = contentType;
        AssetType = data.AssetType;
    }
}

/// <summary>
///     The editable metadata of a clinical asset, shared by the create and update operations.
/// </summary>
/// <param name="FileName">Original file name (required).</param>
/// <param name="StorageUrl">The <c>https://res.cloudinary.com</c> URL of the file.</param>
/// <param name="ContentType">MIME type of the file.</param>
/// <param name="AssetType">Type of the file.</param>
public record ClinicalAssetData(string FileName, string StorageUrl, string ContentType, AssetType AssetType);
