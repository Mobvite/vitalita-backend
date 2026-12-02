using Vitalita.API.Planning.Domain.Model.Commands;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Planning.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="CreateNotificationResource" /> into a <see cref="CreateNotificationCommand" />.
/// </summary>
public static class CreateNotificationCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static CreateNotificationCommand ToCommandFromResource(Requester requester,
        CreateNotificationResource resource) =>
        new(requester, resource.RecipientUserId!.Value, resource.OlderAdultId!.Value,
            Enum.Parse<NotificationType>(resource.Type), resource.Title, resource.Message);
}
