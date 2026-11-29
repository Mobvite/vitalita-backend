namespace Vitalita.API.Subscriptions.Application.Errors;

/// <summary>
///     Errors that can occur when a Subscriptions query is handled.
/// </summary>
public enum SubscriptionsQueryError
{
    /// <summary>The record does not exist.</summary>
    NotFound,

    /// <summary>The record (or the filter) belongs to another user.</summary>
    Forbidden
}
