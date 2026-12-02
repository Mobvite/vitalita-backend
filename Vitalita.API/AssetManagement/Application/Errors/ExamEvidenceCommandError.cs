namespace Vitalita.API.AssetManagement.Application.Errors;

/// <summary>
///     Errors that can occur when an evidence is created or updated.
/// </summary>
public enum ExamEvidenceCommandError
{
    /// <summary>
    ///     The evidence does not exist (update only).
    /// </summary>
    NotFound,

    /// <summary>
    ///     The requester cannot write the records of the older adult of the exam (also when the exam does not exist, for non-administrators).
    /// </summary>
    Forbidden,

    /// <summary>
    ///     The exam does not exist (administrators only; others get Forbidden).
    /// </summary>
    ExamNotFound,

    /// <summary>
    ///     The file does not exist or belongs to another older adult.
    /// </summary>
    AssetNotFound,

    /// <summary>
    ///     The update tries to change the exam or the file.
    /// </summary>
    LinkChangeNotAllowed,

    /// <summary>
    ///     The file is already linked to the exam.
    /// </summary>
    DuplicateEvidence,

    /// <summary>
    ///     An unexpected error occurred while saving the evidence.
    /// </summary>
    UnexpectedError
}
