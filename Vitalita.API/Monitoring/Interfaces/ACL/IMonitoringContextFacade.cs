namespace Vitalita.API.Monitoring.Interfaces.ACL;

/// <summary>
///     Anti-corruption layer facade that other bounded contexts (Asset Management, ...) use to query Monitoring.
/// </summary>
/// <remarks>
///     <para>Other contexts depend only on this interface, never on the Monitoring domain or infrastructure.</para>
///     <para>The facade does not check permissions: callers apply their own access rules to the older adult.</para>
/// </remarks>
public interface IMonitoringContextFacade
{
    /// <summary>
    ///     Gets the older adult of a medical exam.
    /// </summary>
    /// <param name="examId">The medical exam identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The older adult identifier, or <c>null</c> when the exam does not exist.</returns>
    Task<int?> GetMedicalExamOlderAdultIdAsync(int examId, CancellationToken cancellationToken = default);
}
