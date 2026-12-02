using Vitalita.API.AssetManagement.Domain.Model.Exceptions;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model;

namespace Vitalita.API.AssetManagement.Domain.Model.Aggregates;

/// <summary>
///     Emergency report aggregate root: records that an emergency summary was generated, who generated it and its
///     state (US37).
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>The PDF is built in the browser, so a report is usually created already Generated (or Failed) and without file.</description></item>
///         <item><description><see cref="GeneratedByUserId" /> and <see cref="GeneratedAt" /> are set by the server and never change.</description></item>
///         <item><description>An empty or missing file URL means "no file"; otherwise it is an https Cloudinary URL.</description></item>
///         <item><description>Generated and Failed are final on updates; there is no delete.</description></item>
///     </list>
/// </remarks>
public class EmergencyReport : IAuditableEntity
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected EmergencyReport()
    {
        FileUrl = string.Empty;
    }

    /// <summary>
    ///     Records an emergency report in any status.
    /// </summary>
    /// <param name="olderAdultId">Older adult of the report.</param>
    /// <param name="generatedByUserId">IAM user that generated it.</param>
    /// <param name="status">State of the report.</param>
    /// <param name="fileUrl">Stored file (empty or <c>null</c> when it was only downloaded).</param>
    /// <param name="utcNow">The current UTC instant.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an identifier is not positive.</exception>
    /// <exception cref="InvalidStorageUrlException">Thrown when the file URL is not an https Cloudinary URL.</exception>
    public EmergencyReport(int olderAdultId, int generatedByUserId, EmergencyReportStatus status, string? fileUrl,
        DateTime utcNow) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(olderAdultId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(generatedByUserId);
        OlderAdultId = olderAdultId;
        GeneratedByUserId = generatedByUserId;
        GeneratedAt = utcNow;
        FileUrl = NormalizeFileUrl(fileUrl);
        Status = status;
    }

    /// <summary>Gets the server-generated identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the older adult of the report.</summary>
    public int OlderAdultId { get; private set; }

    /// <summary>Gets the IAM user that generated the report.</summary>
    public int GeneratedByUserId { get; private set; }

    /// <summary>Gets the UTC instant of the generation (set by the server).</summary>
    public DateTime GeneratedAt { get; private set; }

    /// <summary>Gets the URL of the stored file (empty when it was only downloaded).</summary>
    public string FileUrl { get; private set; }

    /// <summary>Gets the state of the report.</summary>
    public EmergencyReportStatus Status { get; private set; }

    /// <inheritdoc />
    public DateTime? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    ///     Updates the state and the file of the report.
    /// </summary>
    /// <param name="olderAdultId">The older adult sent by the client; it must be the current one.</param>
    /// <param name="status">The new state.</param>
    /// <param name="fileUrl">The file (empty or <c>null</c> for no file).</param>
    /// <exception cref="OlderAdultChangeNotAllowedException">Thrown when the older adult is another one.</exception>
    /// <exception cref="EmergencyReportStatusTransitionNotAllowedException">Thrown when a final status changes.</exception>
    /// <exception cref="InvalidStorageUrlException">Thrown when the file URL is not an https Cloudinary URL.</exception>
    public void Update(int olderAdultId, EmergencyReportStatus status, string? fileUrl)
    {
        if (olderAdultId != OlderAdultId) throw new OlderAdultChangeNotAllowedException();
        if (Status != EmergencyReportStatus.Pending && status != Status)
            throw new EmergencyReportStatusTransitionNotAllowedException();
        FileUrl = NormalizeFileUrl(fileUrl);
        Status = status;
    }

    private static string NormalizeFileUrl(string? fileUrl)
    {
        if (string.IsNullOrWhiteSpace(fileUrl)) return string.Empty;
        if (!StoredFile.IsCloudinaryUrl(fileUrl)) throw new InvalidStorageUrlException();
        return fileUrl.Trim();
    }
}
