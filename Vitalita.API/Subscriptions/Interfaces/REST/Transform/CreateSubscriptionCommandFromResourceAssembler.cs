using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="CreateSubscriptionResource" /> into a <see cref="CreateSubscriptionCommand" />.
/// </summary>
public static class CreateSubscriptionCommandFromResourceAssembler
{
    /// <summary>Converts the validated resource into the command.</summary>
    public static CreateSubscriptionCommand ToCommandFromResource(Requester requester,
        CreateSubscriptionResource resource) =>
        new(requester, resource.UserId, resource.PlanId!.Value);
}
