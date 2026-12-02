namespace Vitalita.API.Planning.Domain.Model.ValueObjects;

/// <summary>
///     Type of a reminder. Values match the frontend.
/// </summary>
public enum ReminderType
{
    /// <summary>Medical appointment.</summary>
    Appointment,

    /// <summary>Medication.</summary>
    Medication,

    /// <summary>Therapy.</summary>
    Therapy,

    /// <summary>Pending exam result.</summary>
    ExamResult,

    /// <summary>Personal reminder.</summary>
    Other
}
