using System.ComponentModel.DataAnnotations;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST</c> and <c>PUT</c> <c>/exam-evidences</c>. An <c>id</c> in the body is ignored.
/// </summary>
/// <param name="ExamId">Medical exam (required); it cannot change.</param>
/// <param name="AssetId">Stored file of the same older adult (required); it cannot change.</param>
/// <param name="Description">Short description (up to 500 characters).</param>
public record SaveExamEvidenceResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? ExamId,
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? AssetId,
    [StringLength(AssetManagementLimits.DescriptionMaxLength, ErrorMessage = "EvidenceDescriptionLength")]
    string? Description = null);
