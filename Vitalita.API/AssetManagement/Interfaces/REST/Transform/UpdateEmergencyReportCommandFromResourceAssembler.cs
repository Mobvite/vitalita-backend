using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveEmergencyReportResource" /> into a <see cref="UpdateEmergencyReportCommand" />.
/// </summary>
public static class UpdateEmergencyReportCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="id">Report identifier (from the route).</param>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static UpdateEmergencyReportCommand ToCommandFromResource(int id, Requester requester,
        SaveEmergencyReportResource resource) =>
        new(id, requester, resource.OlderAdultId!.Value, Enum.Parse<EmergencyReportStatus>(resource.Status),
            resource.FileUrl);
}
