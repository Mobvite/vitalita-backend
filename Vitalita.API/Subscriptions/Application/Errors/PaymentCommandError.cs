namespace Vitalita.API.Subscriptions.Application.Errors;

/// <summary>
///     Errors that can occur when a subscription is paid.
/// </summary>
public enum PaymentCommandError
{
    /// <summary>The subscription does not exist or belongs to another user.</summary>
    Forbidden,

    /// <summary>The plan of the subscription is free: there is nothing to charge.</summary>
    PlanIsFree,

    /// <summary>The subscription is cancelled and cannot be paid.</summary>
    SubscriptionNotPayable,

    /// <summary>The token of the request has no email of the customer, which Culqi requires.</summary>
    CustomerEmailMissing,

    /// <summary>The gateway declined the charge; a <c>Rejected</c> payment was recorded.</summary>
    Declined,

    /// <summary>The gateway could not be reached or rejected our credentials; nothing was charged or recorded.</summary>
    GatewayUnavailable,

    /// <summary>An unexpected error occurred while saving the payment.</summary>
    UnexpectedError
}
