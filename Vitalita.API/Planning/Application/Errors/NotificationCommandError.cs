namespace Vitalita.API.Planning.Application.Errors;

/// <summary>
///     Errors that can occur when a notification is created or its status changes.
/// </summary>
public enum NotificationCommandError
{
    /// <summary>
    ///     The notification does not exist (status change only).
    /// </summary>
    NotFound,

    /// <summary>
    ///     The requester is not the caregiver in charge (create) or not the recipient (status change).
    /// </summary>
    Forbidden,

    /// <summary>
    ///     The older adult does not exist (administrators only; others get Forbidden).
    /// </summary>
    OlderAdultNotFound,

    /// <summary>
    ///     The recipient cannot read the older adult (neither caregiver in charge nor family with an active access).
    /// </summary>
    RecipientWithoutAccess,

    /// <summary>
    ///     The status sent is neither the current one nor Read.
    /// </summary>
    StatusChangeNotAllowed,

    /// <summary>
    ///     An unexpected error occurred while saving the notification.
    /// </summary>
    UnexpectedError
}
