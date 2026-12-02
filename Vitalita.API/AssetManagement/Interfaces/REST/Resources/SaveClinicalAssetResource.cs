using System.ComponentModel.DataAnnotations;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using AssetTypeValue = Vitalita.API.AssetManagement.Domain.Model.ValueObjects.AssetType;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST</c> and <c>PUT</c> <c>/clinical-assets</c>. The file is uploaded by the browser to Cloudinary;
///     only its metadata is sent. <c>id</c> and <c>uploadedAt</c> sent by the client are ignored.
/// </summary>
/// <param name="OlderAdultId">Older adult owner of the file (required).</param>
/// <param name="FileName">Original file name (required, up to 255 characters).</param>
/// <param name="StorageUrl">The <c>secure_url</c> returned by Cloudinary: <c>https://res.cloudinary.com/...</c> (required).</param>
/// <param name="ContentType"><c>image/jpeg</c>, <c>image/png</c>, <c>image/webp</c> or <c>application/pdf</c> (required; 415 otherwise).</param>
/// <param name="AssetType"><c>ExamImage</c>, <c>ClinicalDocument</c> or <c>EmergencyReport</c> (required).</param>
public record SaveClinicalAssetResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? OlderAdultId,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(AssetManagementLimits.FileNameMaxLength, ErrorMessage = "FileNameLength")]
    string FileName,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(AssetManagementLimits.UrlMaxLength, ErrorMessage = "StorageUrlLength")]
    string StorageUrl,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(AssetManagementLimits.ContentTypeMaxLength, ErrorMessage = "ContentTypeLength")]
    string ContentType,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(AssetTypeValue.ExamImage), nameof(AssetTypeValue.ClinicalDocument),
        nameof(AssetTypeValue.EmergencyReport),
        ErrorMessage = "InvalidAssetType")]
    string AssetType);
