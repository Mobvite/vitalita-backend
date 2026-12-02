namespace Vitalita.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
///     State of a scheduled dose in a medication administration. Values match the frontend.
/// </summary>
public enum AdministrationStatus
{
    /// <summary>The dose is still pending.</summary>
    Pending,

    /// <summary>The dose was given.</summary>
    Administered,

    /// <summary>The dose was skipped on purpose.</summary>
    Skipped
}
