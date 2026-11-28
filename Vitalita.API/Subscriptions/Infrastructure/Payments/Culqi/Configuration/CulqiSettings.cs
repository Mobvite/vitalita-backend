namespace Vitalita.API.Subscriptions.Infrastructure.Payments.Culqi.Configuration;

/// <summary>
///     Culqi settings (section <c>Culqi</c>).
/// </summary>
/// <remarks>
///     The secret key comes only from user-secrets (development, <c>Culqi:SecretKey</c>) or the
///     <c>Culqi__SecretKey</c> environment variable (production); it is never stored in appsettings. Without it the API
///     uses the simulated gateway.
/// </remarks>
public class CulqiSettings
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Culqi";

    /// <summary>Gets or sets the secret key (<c>sk_test_...</c> or <c>sk_live_...</c>).</summary>
    public string? SecretKey { get; set; }

    /// <summary>Gets or sets the base URL of the Culqi API (ends with <c>/</c>).</summary>
    public string BaseUrl { get; set; } = "https://api.culqi.com/v2/";

    /// <summary>Gets or sets the timeout of a charge request, in seconds.</summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>Gets a value indicating whether a secret key is configured.</summary>
    public bool IsConfigured => !string.IsNullOrWhiteSpace(SecretKey);

    /// <summary>
    ///     Checks the settings. The key value is never included in the message.
    /// </summary>
    /// <returns><c>true</c> when the key is missing (simulated gateway) or has the Culqi secret key format.</returns>
    public bool IsValid() =>
        (!IsConfigured || SecretKey!.StartsWith("sk_test_", StringComparison.Ordinal) ||
         SecretKey.StartsWith("sk_live_", StringComparison.Ordinal)) &&
        Uri.TryCreate(BaseUrl, UriKind.Absolute, out _) && TimeoutSeconds is > 0 and <= 120;
}
