using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Repositories;

namespace Vitalita.API.Subscriptions.Application.Internal.Policies;

/// <summary>
///     A user has one subscription in use: when a subscription becomes active, the other active or pending
///     subscriptions of the same user are cancelled.
/// </summary>
/// <remarks>
///     It runs only when a subscription is activated (free plan, or an approved payment), so a declined payment never
///     takes away the plan the user already has. The caller saves the changes.
/// </remarks>
/// <param name="subscriptionRepository">Subscription repository.</param>
public class SingleCurrentSubscriptionPolicy(ISubscriptionRepository subscriptionRepository)
{
    /// <summary>
    ///     Cancels the other current subscriptions of the owner of <paramref name="activated" />.
    /// </summary>
    /// <param name="activated">The subscription that just became active.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The cancelled subscriptions.</returns>
    public async Task<IReadOnlyList<Subscription>> CancelOthersAsync(Subscription activated,
        CancellationToken cancellationToken = default)
    {
        var others = (await subscriptionRepository.FindByUserIdAsync(activated.UserId, cancellationToken))
            .Where(subscription => subscription.IsCurrent && !IsSame(subscription, activated))
            .ToList();
        foreach (var subscription in others)
        {
            subscription.Cancel();
            subscriptionRepository.Update(subscription);
        }

        return others;
    }

    private static bool IsSame(Subscription candidate, Subscription activated) =>
        ReferenceEquals(candidate, activated) || (activated.Id != 0 && candidate.Id == activated.Id);
}
