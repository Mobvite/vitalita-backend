namespace Vitalita.API.Planning.Domain.Model.Exceptions;

/// <summary>
///     Thrown when the recipient tries to change a notification to a status other than Read.
/// </summary>
public class NotificationStatusChangeNotAllowedException() : InvalidOperationException("A notification can only be marked as read.");
