namespace Vitalita.API.Planning.Domain.Model.Exceptions;

/// <summary>
///     Thrown when a reminder is created as Reviewed or Cancelled.
/// </summary>
public class InvalidNewReminderStatusException() : ArgumentException("A new reminder must be Pending or Sent.");
