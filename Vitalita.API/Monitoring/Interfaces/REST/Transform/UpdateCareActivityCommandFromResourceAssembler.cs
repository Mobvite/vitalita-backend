using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveCareActivityResource" /> into a <see cref="UpdateCareActivityCommand" />.
/// </summary>
public static class UpdateCareActivityCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="id">Record identifier (from the route).</param>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static UpdateCareActivityCommand ToCommandFromResource(int id, Requester requester,
        SaveCareActivityResource resource) =>
        new(id, requester, resource.OlderAdultId!.Value,
            CareActivityDataFromResourceAssembler.ToDataFromResource(resource));
}
