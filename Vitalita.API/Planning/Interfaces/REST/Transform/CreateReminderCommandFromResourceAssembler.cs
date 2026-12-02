using Vitalita.API.Planning.Domain.Model.Commands;
using Vitalita.API.Planning.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveReminderResource" /> into a <see cref="CreateReminderCommand" />.
/// </summary>
public static class CreateReminderCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static CreateReminderCommand ToCommandFromResource(Requester requester, SaveReminderResource resource) =>
        new(requester, resource.OlderAdultId!.Value, ReminderDataFromResourceAssembler.ToDataFromResource(resource));
}
