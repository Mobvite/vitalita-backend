namespace Vitalita.API.Planning.Domain.Model.ValueObjects;

/// <summary>
///     State of a reminder. Values match the frontend.
/// </summary>
public enum ReminderStatus
{
    /// <summary>Waiting for its time.</summary>
    Pending,

    /// <summary>Already shown to the caregiver.</summary>
    Sent,

    /// <summary>Reviewed by the caregiver (final).</summary>
    Reviewed,

    /// <summary>Cancelled, for example when its activity ended (final).</summary>
    Cancelled
}
