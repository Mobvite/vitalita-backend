namespace Vitalita.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
///     Category of a medical exam. Values match the frontend.
/// </summary>
public enum ExamCategory
{
    /// <summary>Laboratory test.</summary>
    Laboratory,

    /// <summary>Medical imaging (X-ray, ultrasound, ...).</summary>
    MedicalImaging,

    /// <summary>Medical report.</summary>
    Report
}
