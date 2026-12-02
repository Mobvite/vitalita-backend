using System.ComponentModel.DataAnnotations;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST</c> and <c>PUT</c> <c>/emergency-reports</c>. <c>id</c>, <c>generatedByUserId</c> and
///     <c>generatedAt</c> sent by the client are ignored: they are set by the server.
/// </summary>
/// <param name="OlderAdultId">Older adult of the report (required).</param>
/// <param name="Status"><c>Pending</c>, <c>Generated</c> or <c>Failed</c> (required; any of them on <c>POST</c>).</param>
/// <param name="FileUrl">Stored file: empty or <c>null</c> when the PDF was only downloaded, otherwise <c>https://res.cloudinary.com/...</c>.</param>
public record SaveEmergencyReportResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? OlderAdultId,
    [Required(ErrorMessage = "RequiredField")]
    [AllowedValues(nameof(EmergencyReportStatus.Pending), nameof(EmergencyReportStatus.Generated),
        nameof(EmergencyReportStatus.Failed), ErrorMessage = "InvalidEmergencyReportStatus")]
    string Status,
    [StringLength(AssetManagementLimits.UrlMaxLength, ErrorMessage = "StorageUrlLength")]
    string? FileUrl = null);
