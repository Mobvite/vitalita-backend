namespace Vitalita.API.AssetManagement.Domain.Model.ValueObjects;

/// <summary>
///     Type of a stored file. Values match the frontend.
/// </summary>
public enum AssetType
{
    /// <summary>Photo of an exam result.</summary>
    ExamImage,

    /// <summary>Clinical document (for example a PDF).</summary>
    ClinicalDocument,

    /// <summary>Emergency report.</summary>
    EmergencyReport
}
