namespace Vitalita.API.Planning.Domain.Model.ValueObjects;

/// <summary>
///     Lengths and tolerances shared by the Planning aggregates, resources and columns.
/// </summary>
public static class PlanningLimits
{
    /// <summary>Maximum length of a reminder message and of a notification message.</summary>
    public const int MessageMaxLength = 500;

    /// <summary>Maximum length of a notification title.</summary>
    public const int TitleMaxLength = 100;

    /// <summary>Maximum length of the enum columns.</summary>
    public const int EnumMaxLength = 20;

    /// <summary>Tolerance for client clocks: a new reminder can be at most this far in the past.</summary>
    public static readonly TimeSpan MaxClockSkew = TimeSpan.FromMinutes(5);

    /// <summary>Two instants closer than this are the same instant (the client sends back the value it received).</summary>
    public static readonly TimeSpan SameInstantTolerance = TimeSpan.FromSeconds(1);
}
