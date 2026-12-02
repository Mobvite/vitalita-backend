namespace Vitalita.API.AssetManagement.Domain.Model.Exceptions;

/// <summary>
///     Thrown when an update tries to link an evidence to another exam or file.
/// </summary>
public class EvidenceLinkChangeNotAllowedException() : InvalidOperationException("The exam and the file of an evidence cannot be changed.");
