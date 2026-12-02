using Vitalita.API.Monitoring.Interfaces.ACL;

namespace Vitalita.API.AssetManagement.Application.Internal.OutboundServices;

/// <summary>
///     <see cref="IExternalMonitoringService" /> on top of the Monitoring ACL facade.
/// </summary>
/// <param name="monitoringContextFacade">The Monitoring ACL facade.</param>
public class ExternalMonitoringService(IMonitoringContextFacade monitoringContextFacade) : IExternalMonitoringService
{
    /// <inheritdoc />
    public Task<int?> GetExamOlderAdultIdAsync(int examId, CancellationToken cancellationToken = default) =>
        monitoringContextFacade.GetMedicalExamOlderAdultIdAsync(examId, cancellationToken);
}
