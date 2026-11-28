namespace Vitalita.API.Subscriptions.Application.Errors;

/// <summary>
///     Errors that can occur when a subscription is created or its status is changed.
/// </summary>
public enum SubscriptionCommandError
{
    /// <summary>The subscription does not exist (status change only).</summary>
    NotFound,

    /// <summary>The requester is not the owner (or sent another user).</summary>
    Forbidden,

    /// <summary>The plan does not exist.</summary>
    PlanNotFound,

    /// <summary>The plan exists but can no longer be contracted.</summary>
    PlanNotAvailable,

    /// <summary>The request tries to change the user or the plan of the subscription.</summary>
    OwnerOrPlanChangeNotAllowed,

    /// <summary>The requested status cannot be set (only Cancelled is accepted).</summary>
    InvalidStatusTransition,

    /// <summary>An unexpected error occurred while saving the subscription.</summary>
    UnexpectedError
}
