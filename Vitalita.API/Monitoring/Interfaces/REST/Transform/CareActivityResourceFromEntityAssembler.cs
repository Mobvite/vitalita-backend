using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;

namespace Vitalita.API.Monitoring.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="CareActivity" /> into a <see cref="CareActivityResource" />.
/// </summary>
public static class CareActivityResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity into its resource.
    /// </summary>
    /// <param name="entity">The care activity.</param>
    /// <returns>The resource.</returns>
    public static CareActivityResource ToResourceFromEntity(CareActivity entity) =>
        new(entity.Id, entity.OlderAdultId, entity.RecordedByUserId, entity.ActivityType, entity.Description,
            entity.PerformedAt, entity.Completed);
}
