namespace Vitalita.API.Planning.Domain.Model.ValueObjects;

/// <summary>
///     State of a notification. Values match the frontend.
/// </summary>
public enum NotificationStatus
{
    /// <summary>Not delivered yet.</summary>
    Pending,

    /// <summary>Delivered to the recipient (state of a new notification).</summary>
    Sent,

    /// <summary>Opened by the recipient (final).</summary>
    Read,

    /// <summary>The delivery failed.</summary>
    Failed
}
