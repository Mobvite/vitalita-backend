namespace Vitalita.API.Planning.Domain.Model.Exceptions;

/// <summary>
///     Thrown when a reviewed or cancelled reminder tries to change its status.
/// </summary>
public class ReminderStatusTransitionNotAllowedException() : InvalidOperationException("A reviewed or cancelled reminder cannot change its status.");
