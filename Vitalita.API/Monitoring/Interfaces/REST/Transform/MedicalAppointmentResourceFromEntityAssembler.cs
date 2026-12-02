using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="MedicalAppointment" /> into a <see cref="MedicalAppointmentResource" />.
/// </summary>
public static class MedicalAppointmentResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity into its resource.
    /// </summary>
    /// <param name="entity">The medical appointment.</param>
    /// <returns>The resource.</returns>
    public static MedicalAppointmentResource ToResourceFromEntity(MedicalAppointment entity) =>
        new(entity.Id, entity.OlderAdultId, entity.Specialty, entity.DoctorName, entity.Location,
            entity.ScheduledAt, entity.Status, entity.Result, entity.Observations);
}
