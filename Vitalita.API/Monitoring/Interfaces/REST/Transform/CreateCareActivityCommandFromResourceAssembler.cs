using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveCareActivityResource" /> into a <see cref="CreateCareActivityCommand" />.
/// </summary>
public static class CreateCareActivityCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static CreateCareActivityCommand ToCommandFromResource(Requester requester,
        SaveCareActivityResource resource) =>
        new(requester, resource.OlderAdultId!.Value,
            CareActivityDataFromResourceAssembler.ToDataFromResource(resource));
}
