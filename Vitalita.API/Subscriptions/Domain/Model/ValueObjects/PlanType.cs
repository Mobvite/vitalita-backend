namespace Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Commercial tier of a plan.
/// </summary>
public enum PlanType
{
    /// <summary>Free plan, used when a caregiver has no paid subscription.</summary>
    Freemium,

    /// <summary>Plan for a family that cares for a few older adults.</summary>
    Pro,

    /// <summary>Plan for care agencies.</summary>
    Agency
}
