namespace Vitalita.API.Monitoring.Application.Errors;

/// <summary>
///     Errors that can occur when a medical exam is created or updated.
/// </summary>
public enum MedicalExamCommandError
{
    /// <summary>
    ///     The record does not exist (update only).
    /// </summary>
    NotFound,

    /// <summary>
    ///     The requester cannot write the records of the older adult (also when it does not exist, for non-administrators).
    /// </summary>
    Forbidden,

    /// <summary>
    ///     The older adult does not exist (administrators only; others get Forbidden).
    /// </summary>
    OlderAdultNotFound,

    /// <summary>
    ///     The update tries to move the record to another older adult.
    /// </summary>
    OlderAdultChangeNotAllowed,

    /// <summary>
    ///     A completed exam has no result summary.
    /// </summary>
    ResultSummaryRequired,

    /// <summary>
    ///     A completed exam cannot go back to a pending status.
    /// </summary>
    StatusTransitionNotAllowed,

    /// <summary>
    ///     An unexpected error occurred while saving the medical exam.
    /// </summary>
    UnexpectedError
}
