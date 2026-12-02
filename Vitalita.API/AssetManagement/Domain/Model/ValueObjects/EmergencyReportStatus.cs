namespace Vitalita.API.AssetManagement.Domain.Model.ValueObjects;

/// <summary>
///     State of an emergency report. Values match the frontend.
/// </summary>
public enum EmergencyReportStatus
{
    /// <summary>Being generated.</summary>
    Pending,

    /// <summary>Generated (final).</summary>
    Generated,

    /// <summary>The generation failed (final).</summary>
    Failed
}
