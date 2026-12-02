using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveMedicalAppointmentResource" /> into the <see cref="MedicalAppointmentData" /> shared by the create and
///     update commands.
/// </summary>
public static class MedicalAppointmentDataFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the record data.
    /// </summary>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The data.</returns>
    public static MedicalAppointmentData ToDataFromResource(SaveMedicalAppointmentResource resource) =>
        new(resource.Specialty, resource.DoctorName, resource.Location, resource.ScheduledAt!.Value,
            Enum.Parse<AppointmentStatus>(resource.Status), resource.Result, resource.Observations);
}
