namespace Vitalita.API.AssetManagement.Domain.Model.Exceptions;

/// <summary>
///     Thrown when an update tries to move a record to another older adult.
/// </summary>
public class OlderAdultChangeNotAllowedException() : InvalidOperationException("The older adult of a record cannot be changed.");
