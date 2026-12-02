namespace Vitalita.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
///     State of a medical appointment. Values match the frontend.
/// </summary>
public enum AppointmentStatus
{
    /// <summary>The appointment is ahead (the only state that can change).</summary>
    Scheduled,

    /// <summary>The visit took place; its result can still be corrected.</summary>
    Completed,

    /// <summary>The appointment was cancelled.</summary>
    Cancelled
}
