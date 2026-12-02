namespace Vitalita.API.AssetManagement.Domain.Model.ValueObjects;

/// <summary>
///     Rules of the files kept by Vitalita: the browser uploads them to Cloudinary and the API stores only the URL.
/// </summary>
public static class StoredFile
{
    /// <summary>Host of the Cloudinary delivery URLs (<c>secure_url</c>).</summary>
    public const string CloudinaryHost = "res.cloudinary.com";

    /// <summary>MIME types accepted for clinical files (same list as the frontend).</summary>
    public static readonly IReadOnlySet<string> AllowedContentTypes =
        new HashSet<string>(StringComparer.Ordinal) { "image/jpeg", "image/png", "image/webp", "application/pdf" };

    /// <summary>
    ///     Checks whether a URL is an <c>https</c> Cloudinary delivery URL.
    /// </summary>
    /// <param name="url">The URL.</param>
    /// <returns><c>true</c> for <c>https://res.cloudinary.com/...</c>.</returns>
    public static bool IsCloudinaryUrl(string? url) =>
        Uri.TryCreate(url?.Trim(), UriKind.Absolute, out var uri) &&
        uri.Scheme == Uri.UriSchemeHttps &&
        string.Equals(uri.Host, CloudinaryHost, StringComparison.OrdinalIgnoreCase) &&
        uri.AbsolutePath.Length > 1 &&
        string.IsNullOrEmpty(uri.UserInfo);

    /// <summary>
    ///     Normalizes a MIME type (trimmed, lower case, without parameters).
    /// </summary>
    /// <param name="contentType">The MIME type sent by the client.</param>
    /// <returns>The normalized MIME type.</returns>
    public static string NormalizeContentType(string? contentType) =>
        (contentType ?? string.Empty).Split(';')[0].Trim().ToLowerInvariant();
}
