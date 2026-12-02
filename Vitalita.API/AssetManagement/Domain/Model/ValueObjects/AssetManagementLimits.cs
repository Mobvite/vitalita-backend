namespace Vitalita.API.AssetManagement.Domain.Model.ValueObjects;

/// <summary>
///     Lengths and formats shared by the Asset Management aggregates, resources and columns.
/// </summary>
public static class AssetManagementLimits
{
    /// <summary>Maximum length of a file name.</summary>
    public const int FileNameMaxLength = 255;

    /// <summary>Maximum length of a storage or file URL.</summary>
    public const int UrlMaxLength = 2048;

    /// <summary>Maximum length of a MIME type.</summary>
    public const int ContentTypeMaxLength = 100;

    /// <summary>Maximum length of an evidence description.</summary>
    public const int DescriptionMaxLength = 500;

    /// <summary>Maximum length of the enum columns.</summary>
    public const int EnumMaxLength = 20;
}
