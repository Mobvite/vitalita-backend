namespace Vitalita.API.AssetManagement.Application.Errors;

/// <summary>
///     Errors that can occur when a clinical asset is registered or updated.
/// </summary>
public enum ClinicalAssetCommandError
{
    /// <summary>
    ///     The clinical asset does not exist (update only).
    /// </summary>
    NotFound,

    /// <summary>
    ///     The requester cannot write the files of the older adult (also when it does not exist, for non-administrators).
    /// </summary>
    Forbidden,

    /// <summary>
    ///     The older adult does not exist (administrators only; others get Forbidden).
    /// </summary>
    OlderAdultNotFound,

    /// <summary>
    ///     The update tries to move the file to another older adult.
    /// </summary>
    OlderAdultChangeNotAllowed,

    /// <summary>
    ///     The storage URL is not an https Cloudinary URL.
    /// </summary>
    InvalidStorageUrl,

    /// <summary>
    ///     The MIME type is not image/jpeg, image/png, image/webp or application/pdf.
    /// </summary>
    UnsupportedContentType,

    /// <summary>
    ///     An unexpected error occurred while saving the clinical asset.
    /// </summary>
    UnexpectedError
}
