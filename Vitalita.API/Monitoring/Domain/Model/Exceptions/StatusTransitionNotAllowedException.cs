namespace Vitalita.API.Monitoring.Domain.Model.Exceptions;

/// <summary>
///     Thrown when a medical appointment or exam tries to leave a final status.
/// </summary>
/// <param name="from">The current status.</param>
/// <param name="to">The requested status.</param>
public class StatusTransitionNotAllowedException(string from, string to) : InvalidOperationException(
    $"The status cannot change from {from} to {to}.");
