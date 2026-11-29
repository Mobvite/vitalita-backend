using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Commands;

namespace Vitalita.API.Subscriptions.Application.Services;

/// <summary>
///     Command service of the <see cref="Subscription" /> aggregate.
/// </summary>
public interface ISubscriptionCommandService
{
    /// <summary>
    ///     Subscribes the requester to a plan (active for the free plan, pending payment otherwise).
    /// </summary>
    Task<Result<Subscription, SubscriptionCommandError>> Handle(CreateSubscriptionCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Changes the status of a subscription of the requester (only to cancel it).
    /// </summary>
    Task<Result<Subscription, SubscriptionCommandError>> Handle(UpdateSubscriptionStatusCommand command,
        CancellationToken cancellationToken = default);
}
