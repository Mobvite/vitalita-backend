namespace Vitalita.API.AssetManagement.Domain.Model.Exceptions;

/// <summary>
///     Thrown when the MIME type of a clinical file is not one of the accepted types.
/// </summary>
public class UnsupportedContentTypeException()
    : ArgumentException("The file type must be image/jpeg, image/png, image/webp or application/pdf.");
