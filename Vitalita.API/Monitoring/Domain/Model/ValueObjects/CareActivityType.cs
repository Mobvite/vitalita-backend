namespace Vitalita.API.Monitoring.Domain.Model.ValueObjects;

/// <summary>
///     Category of a care activity or patient note. Values match the frontend.
/// </summary>
public enum CareActivityType
{
    /// <summary>General observation.</summary>
    Observation,

    /// <summary>Medication related note.</summary>
    Medication,

    /// <summary>Feeding.</summary>
    Feeding,

    /// <summary>Symptom.</summary>
    Symptom,

    /// <summary>Therapy.</summary>
    Therapy
}
