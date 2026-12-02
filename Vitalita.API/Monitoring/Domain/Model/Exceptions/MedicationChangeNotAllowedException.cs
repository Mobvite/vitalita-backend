namespace Vitalita.API.Monitoring.Domain.Model.Exceptions;

/// <summary>
///     Thrown when an update tries to move a medication administration to another medication.
/// </summary>
public class MedicationChangeNotAllowedException() : InvalidOperationException(
    "The medication of an administration cannot be changed.");
