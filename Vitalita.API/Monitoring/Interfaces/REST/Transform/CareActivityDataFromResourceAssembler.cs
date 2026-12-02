using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveCareActivityResource" /> into the <see cref="CareActivityData" /> shared by the create and
///     update commands.
/// </summary>
public static class CareActivityDataFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the record data.
    /// </summary>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The data.</returns>
    public static CareActivityData ToDataFromResource(SaveCareActivityResource resource) =>
        new(Enum.Parse<CareActivityType>(resource.ActivityType), resource.Description,
            resource.PerformedAt!.Value, resource.Completed ?? true);
}
