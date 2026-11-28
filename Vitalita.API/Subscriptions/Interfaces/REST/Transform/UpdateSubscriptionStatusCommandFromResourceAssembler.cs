using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Transform;

/// <summary>
///     Converts an <see cref="UpdateSubscriptionResource" /> into an <see cref="UpdateSubscriptionStatusCommand" />.
/// </summary>
public static class UpdateSubscriptionStatusCommandFromResourceAssembler
{
    /// <summary>Converts the validated resource into the command.</summary>
    public static UpdateSubscriptionStatusCommand ToCommandFromResource(int id, Requester requester,
        UpdateSubscriptionResource resource) =>
        new(id, requester, resource.Status!.Value, resource.UserId, resource.PlanId);
}
