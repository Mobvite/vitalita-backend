namespace Vitalita.API.Planning.Domain.Model.Exceptions;

/// <summary>
///     Thrown when a new or rescheduled reminder is earlier than now minus the allowed clock skew.
/// </summary>
public class ScheduledAtInPastException() : ArgumentException("The reminder date and time must be in the future.");
