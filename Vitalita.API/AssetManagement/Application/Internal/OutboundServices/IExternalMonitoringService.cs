namespace Vitalita.API.AssetManagement.Application.Internal.OutboundServices;

/// <summary>
///     What Asset Management needs from the Monitoring context, expressed in its own terms.
/// </summary>
public interface IExternalMonitoringService
{
    /// <summary>
    ///     Gets the older adult of a medical exam.
    /// </summary>
    /// <param name="examId">Medical exam identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The older adult identifier, or <c>null</c> when the exam does not exist.</returns>
    Task<int?> GetExamOlderAdultIdAsync(int examId, CancellationToken cancellationToken = default);
}
