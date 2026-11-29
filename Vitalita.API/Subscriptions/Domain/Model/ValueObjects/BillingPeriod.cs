namespace Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     How often a plan is paid.
/// </summary>
public enum BillingPeriod
{
    /// <summary>One payment covers one calendar month.</summary>
    Monthly,

    /// <summary>One payment covers one calendar year.</summary>
    Annual
}
