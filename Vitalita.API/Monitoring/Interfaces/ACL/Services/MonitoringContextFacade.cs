using Vitalita.API.Monitoring.Domain.Repositories;

namespace Vitalita.API.Monitoring.Interfaces.ACL.Services;

/// <summary>
///     <see cref="IMonitoringContextFacade" /> on top of the Monitoring repositories.
/// </summary>
/// <param name="examRepository">Medical exam repository.</param>
public class MonitoringContextFacade(IMedicalExamRepository examRepository) : IMonitoringContextFacade
{
    /// <inheritdoc />
    public async Task<int?> GetMedicalExamOlderAdultIdAsync(int examId, CancellationToken cancellationToken = default)
    {
        if (examId <= 0) return null;
        return (await examRepository.FindByIdAsync(examId, cancellationToken))?.OlderAdultId;
    }
}
