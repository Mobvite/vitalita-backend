namespace Vitalita.API.Subscriptions.Domain.Model.Exceptions;

/// <summary>
///     Thrown when a payment is registered for a subscription that cannot be paid (cancelled, or a free plan).
/// </summary>
/// <param name="message">Description of the problem.</param>
public class SubscriptionNotPayableException(string message) : InvalidOperationException(message);
