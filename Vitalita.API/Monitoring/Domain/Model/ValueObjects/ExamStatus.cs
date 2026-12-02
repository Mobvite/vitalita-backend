namespace Vitalita.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
///     State of a medical exam. Values match the frontend.
/// </summary>
public enum ExamStatus
{
    /// <summary>The exam was requested by the doctor.</summary>
    Requested,

    /// <summary>The exam was taken and its result is pending.</summary>
    PendingResult,

    /// <summary>The result is registered (final state).</summary>
    Completed
}
