namespace Vitalita.API.Planning.Application.Errors;

/// <summary>
///     Errors that can occur when a reminder is created or updated.
/// </summary>
public enum ReminderCommandError
{
    /// <summary>
    ///     The reminder does not exist (update only).
    /// </summary>
    NotFound,

    /// <summary>
    ///     The requester cannot write the reminders of the older adult (also when it does not exist, for non-administrators).
    /// </summary>
    Forbidden,

    /// <summary>
    ///     The older adult does not exist (administrators only; others get Forbidden).
    /// </summary>
    OlderAdultNotFound,

    /// <summary>
    ///     The update tries to move the reminder to another older adult.
    /// </summary>
    OlderAdultChangeNotAllowed,

    /// <summary>
    ///     The new or changed instant is in the past.
    /// </summary>
    ScheduledAtInPast,

    /// <summary>
    ///     A new reminder is Reviewed or Cancelled.
    /// </summary>
    InvalidNewStatus,

    /// <summary>
    ///     A reviewed or cancelled reminder tries to change its status.
    /// </summary>
    StatusTransitionNotAllowed,

    /// <summary>
    ///     An unexpected error occurred while saving the reminder.
    /// </summary>
    UnexpectedError
}
