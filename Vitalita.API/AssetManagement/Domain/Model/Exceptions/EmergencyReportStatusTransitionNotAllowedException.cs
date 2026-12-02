namespace Vitalita.API.AssetManagement.Domain.Model.Exceptions;

/// <summary>
///     Thrown when a generated or failed emergency report tries to change its status.
/// </summary>
public class EmergencyReportStatusTransitionNotAllowedException()
    : InvalidOperationException("A generated or failed emergency report cannot change its status.");
