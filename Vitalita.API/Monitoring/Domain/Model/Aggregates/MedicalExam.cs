using Vitalita.API.Monitoring.Domain.Model.Exceptions;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model;

namespace Vitalita.API.Monitoring.Domain.Model.Aggregates;

/// <summary>
///     Medical exam aggregate root: a requested or taken exam and its result (US18).
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>The exam type (its name) and the date are required; a requested exam can have a future date.</description></item>
///         <item><description>A <see cref="ExamStatus.Completed" /> exam needs a result summary and is final (it does not go back to pending).</description></item>
///         <item><description>There is no delete and the older adult never changes.</description></item>
///     </list>
/// </remarks>
public class MedicalExam : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected MedicalExam()
    {
        ExamType = ResultSummary = string.Empty;
    }

    /// <summary>
    ///     Registers a medical exam.
    /// </summary>
    /// <param name="olderAdultId">Older adult of the exam.</param>
    /// <param name="data">The exam data.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="olderAdultId" /> is not positive.</exception>
    /// <exception cref="ArgumentException">Thrown when the exam type is missing.</exception>
    /// <exception cref="ResultSummaryRequiredException">Thrown when a completed exam has no result summary.</exception>
    public MedicalExam(int olderAdultId, MedicalExamData data) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olderAdultId);
        OlderAdultId = olderAdultId;
        SetData(data);
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the older adult of the exam.</summary>
    public int OlderAdultId { get; private set; }

    /// <summary>Gets the name of the exam, for example <c>Hemograma completo</c>.</summary>
    public string ExamType { get; private set; }

    /// <summary>Gets the category of the exam.</summary>
    public ExamCategory Category { get; private set; }

    /// <summary>Gets the UTC instant of the exam (future for a requested exam).</summary>
    public DateTime PerformedAt { get; private set; }

    /// <summary>Gets the summary of the result (may be empty while pending).</summary>
    public string ResultSummary { get; private set; }

    /// <summary>Gets the state of the exam.</summary>
    public ExamStatus Status { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Replaces the exam data (also to register its result).
    /// </summary>
    /// <param name="olderAdultId">The older adult sent by the client; it must be the current one.</param>
    /// <param name="data">The new data.</param>
    /// <exception cref="OlderAdultChangeNotAllowedException">Thrown when the older adult is another one.</exception>
    /// <exception cref="StatusTransitionNotAllowedException">Thrown when a completed exam goes back to pending.</exception>
    /// <exception cref="ResultSummaryRequiredException">Thrown when a completed exam has no result summary.</exception>
    public void Update(int olderAdultId, MedicalExamData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (olderAdultId != OlderAdultId) throw new OlderAdultChangeNotAllowedException();
        if (Status == ExamStatus.Completed && data.Status != ExamStatus.Completed)
            throw new StatusTransitionNotAllowedException(Status.ToString(), data.Status.ToString());
        SetData(data);
    }

    private void SetData(MedicalExamData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentException.ThrowIfNullOrWhiteSpace(data.ExamType);
        var resultSummary = data.ResultSummary?.Trim() ?? string.Empty;
        if (data.Status == ExamStatus.Completed && resultSummary.Length == 0)
            throw new ResultSummaryRequiredException();
        ExamType = data.ExamType.Trim();
        Category = data.Category;
        PerformedAt = RecordedInstant.AsUtc(data.PerformedAt);
        ResultSummary = resultSummary;
        Status = data.Status;
    }
}

/// <summary>
///     The editable data of a medical exam, shared by the create and update operations.
/// </summary>
/// <param name="ExamType">Name of the exam (required).</param>
/// <param name="Category">Category of the exam.</param>
/// <param name="PerformedAt">UTC instant of the exam (a requested exam can be in the future).</param>
/// <param name="ResultSummary">Summary of the result (required when completed).</param>
/// <param name="Status">State of the exam.</param>
public record MedicalExamData(
    string ExamType,
    ExamCategory Category,
    DateTime PerformedAt,
    string? ResultSummary,
    ExamStatus Status);
