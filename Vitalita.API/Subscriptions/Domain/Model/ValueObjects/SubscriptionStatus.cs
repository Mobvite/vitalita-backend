namespace Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Lifecycle of a subscription.
/// </summary>
/// <remarks>
///     <c>Pending → Active</c> with an approved payment, <c>Active → Expired</c> when the paid period ends, and
///     <c>Pending | Active | Expired → Cancelled</c> by the owner (or when another subscription becomes active).
/// </remarks>
public enum SubscriptionStatus
{
    /// <summary>Paid plan created but not paid yet: it gives no benefits.</summary>
    Pending,

    /// <summary>The plan can be used (the free plan, or a paid plan inside its paid period).</summary>
    Active,

    /// <summary>Ended by the owner or replaced by another subscription. Final.</summary>
    Cancelled,

    /// <summary>The paid period ended. A new payment activates it again.</summary>
    Expired
}
