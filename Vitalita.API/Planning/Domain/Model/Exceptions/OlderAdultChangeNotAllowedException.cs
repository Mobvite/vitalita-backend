namespace Vitalita.API.Planning.Domain.Model.Exceptions;

/// <summary>
///     Thrown when an update tries to move a reminder to another older adult.
/// </summary>
public class OlderAdultChangeNotAllowedException() : InvalidOperationException("The older adult of a reminder cannot be changed.");
