using Vitalita.API.AssetManagement.Domain.Model.Exceptions;
using Vitalita.API.Shared.Domain.Model;

namespace Vitalita.API.AssetManagement.Domain.Model.Aggregates;

/// <summary>
///     Exam evidence: links a stored file with the medical exam it proves (US19).
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>The exam (Monitoring) and the file belong to the same older adult, kept in <see cref="OlderAdultId" /> for the access checks.</description></item>
///         <item><description>The exam and the file never change; only the description can be edited.</description></item>
///         <item><description>A file is linked to an exam once (unique pair).</description></item>
///     </list>
/// </remarks>
public class ExamEvidence : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected ExamEvidence()
    {
        Description = string.Empty;
    }

    /// <summary>
    ///     Links a file to an exam.
    /// </summary>
    /// <param name="examId">Medical exam (Monitoring).</param>
    /// <param name="assetId">Stored file of the same older adult.</param>
    /// <param name="olderAdultId">Older adult of the exam and the file.</param>
    /// <param name="description">Short description.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an identifier is not positive.</exception>
    public ExamEvidence(int examId, int assetId, int olderAdultId, string? description) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(examId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(assetId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olderAdultId);
        ExamId = examId;
        AssetId = assetId;
        OlderAdultId = olderAdultId;
        Description = description?.Trim() ?? string.Empty;
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the medical exam (Monitoring) of the evidence.</summary>
    public int ExamId { get; private set; }

    /// <summary>Gets the stored file of the evidence.</summary>
    public int AssetId { get; private set; }

    /// <summary>Gets the older adult of the exam and the file.</summary>
    public int OlderAdultId { get; private set; }

    /// <summary>Gets the short description (may be empty).</summary>
    public string Description { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Replaces the description. The exam and the file sent by the client must be the current ones.
    /// </summary>
    /// <param name="examId">The exam sent by the client.</param>
    /// <param name="assetId">The file sent by the client.</param>
    /// <param name="description">The new description.</param>
    /// <exception cref="EvidenceLinkChangeNotAllowedException">Thrown when the exam or the file is another one.</exception>
    public void Update(int examId, int assetId, string? description)
    {
        if (examId != ExamId || assetId != AssetId) throw new EvidenceLinkChangeNotAllowedException();
        Description = description?.Trim() ?? string.Empty;
    }
}
