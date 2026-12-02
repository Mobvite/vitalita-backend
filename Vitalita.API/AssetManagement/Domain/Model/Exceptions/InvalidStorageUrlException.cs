namespace Vitalita.API.AssetManagement.Domain.Model.Exceptions;

/// <summary>
///     Thrown when a storage or file URL is not an <c>https://res.cloudinary.com/...</c> URL.
/// </summary>
public class InvalidStorageUrlException() : ArgumentException("The URL must be an https Cloudinary URL.");
