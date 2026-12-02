using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Interfaces.REST.Resources;

namespace Vitalita.API.Planning.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="Reminder" /> into a <see cref="ReminderResource" />.
/// </summary>
public static class ReminderResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity into its resource.
    /// </summary>
    /// <param name="entity">The reminder.</param>
    /// <returns>The resource.</returns>
    public static ReminderResource ToResourceFromEntity(Reminder entity) =>
        new(entity.Id, entity.OlderAdultId, entity.UserId, entity.RelatedRecordId, entity.Type, entity.Message,
            entity.ScheduledAt, entity.Status, entity.ReviewedAt);
}
