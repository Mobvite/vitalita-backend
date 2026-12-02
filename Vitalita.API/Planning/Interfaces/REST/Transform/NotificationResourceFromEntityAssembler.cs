using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Interfaces.REST.Resources;

namespace Vitalita.API.Planning.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="Notification" /> into a <see cref="NotificationResource" />.
/// </summary>
public static class NotificationResourceFromEntityAssembler
{
    /// <summary>
    ///     Converts the entity into its resource.
    /// </summary>
    /// <param name="entity">The notification.</param>
    /// <returns>The resource.</returns>
    public static NotificationResource ToResourceFromEntity(Notification entity) =>
        new(entity.Id, entity.RecipientUserId, entity.OlderAdultId, entity.Type, entity.Title, entity.Message,
            entity.Status, entity.CreatedAt, entity.ReadAt);
}
