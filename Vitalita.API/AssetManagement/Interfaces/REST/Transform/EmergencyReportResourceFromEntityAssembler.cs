using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="EmergencyReport" /> into a <see cref="EmergencyReportResource" />.
/// </summary>
public static class EmergencyReportResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity into its resource.
    /// </summary>
    /// <param name="entity">The emergency report.</param>
    /// <returns>The resource.</returns>
    public static EmergencyReportResource ToResourceFromEntity(EmergencyReport entity) =>
        new(entity.Id, entity.OlderAdultId, entity.GeneratedByUserId, entity.GeneratedAt, entity.FileUrl,
            entity.Status);
}
