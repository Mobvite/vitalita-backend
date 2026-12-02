using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveEmergencyReportResource" /> into a <see cref="CreateEmergencyReportCommand" />.
/// </summary>
public static class CreateEmergencyReportCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static CreateEmergencyReportCommand ToCommandFromResource(Requester requester,
        SaveEmergencyReportResource resource) =>
        new(requester, resource.OlderAdultId!.Value, Enum.Parse<EmergencyReportStatus>(resource.Status),
            resource.FileUrl);
}
