namespace Vitalita.API.Monitoring.Domain.Model.Exceptions;

/// <summary>
///     Thrown when the scheduled time of a medication administration is not <c>HH:mm</c>.
/// </summary>
public class InvalidScheduledTimeException() : ArgumentException("The scheduled time must be HH:mm.");
