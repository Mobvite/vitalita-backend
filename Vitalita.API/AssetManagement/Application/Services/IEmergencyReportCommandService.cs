using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.AssetManagement.Application.Services;

/// <summary>
///     Command service of the <see cref="EmergencyReport" /> aggregate.
/// </summary>
public interface IEmergencyReportCommandService
{
    /// <summary>
    ///     Records an emergency report.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created record or the error.</returns>
    Task<Result<EmergencyReport, EmergencyReportCommandError>> Handle(CreateEmergencyReportCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Updates the state and the file of an emergency report.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated record or the error.</returns>
    Task<Result<EmergencyReport, EmergencyReportCommandError>> Handle(UpdateEmergencyReportCommand command,
        CancellationToken cancellationToken = default);
}
