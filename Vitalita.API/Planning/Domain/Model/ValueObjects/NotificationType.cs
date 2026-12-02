namespace Vitalita.API.Planning.Domain.Model.ValueObjects;

/// <summary>
///     Type of a notification. Values match the frontend.
/// </summary>
public enum NotificationType
{
    /// <summary>Update of the health of the older adult.</summary>
    HealthUpdate,

    /// <summary>Update of an appointment.</summary>
    AppointmentUpdate,

    /// <summary>Update of an exam.</summary>
    ExamUpdate,

    /// <summary>Emergency.</summary>
    Emergency,

    /// <summary>Invitation.</summary>
    Invitation
}
