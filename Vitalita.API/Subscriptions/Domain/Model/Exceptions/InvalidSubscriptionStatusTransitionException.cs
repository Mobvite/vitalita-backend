using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Exceptions;

/// <summary>
///     Thrown when a subscription cannot move to the requested status.
/// </summary>
/// <param name="from">The current status.</param>
/// <param name="to">The requested status.</param>
public class InvalidSubscriptionStatusTransitionException(SubscriptionStatus from, SubscriptionStatus to)
    : InvalidOperationException($"A subscription cannot change from {from} to {to}.");
