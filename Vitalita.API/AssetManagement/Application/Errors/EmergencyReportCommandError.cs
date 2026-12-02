namespace Vitalita.API.AssetManagement.Application.Errors;

/// <summary>
///     Errors that can occur when an emergency report is recorded or updated.
/// </summary>
public enum EmergencyReportCommandError
{
    /// <summary>
    ///     The report does not exist (update only).
    /// </summary>
    NotFound,

    /// <summary>
    ///     The requester cannot read the older adult (create) or is not the author (update).
    /// </summary>
    Forbidden,

    /// <summary>
    ///     The older adult does not exist (administrators only; others get Forbidden).
    /// </summary>
    OlderAdultNotFound,

    /// <summary>
    ///     The update tries to move the report to another older adult.
    /// </summary>
    OlderAdultChangeNotAllowed,

    /// <summary>
    ///     The file URL is neither empty nor an https Cloudinary URL.
    /// </summary>
    InvalidFileUrl,

    /// <summary>
    ///     A generated or failed report tries to change its status.
    /// </summary>
    StatusTransitionNotAllowed,

    /// <summary>
    ///     An unexpected error occurred while saving the report.
    /// </summary>
    UnexpectedError
}
