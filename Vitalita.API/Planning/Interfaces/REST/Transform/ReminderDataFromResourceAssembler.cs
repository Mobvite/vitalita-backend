using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Planning.Interfaces.REST.Resources;

namespace Vitalita.API.Planning.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveReminderResource" /> into the <see cref="ReminderData" /> shared by the create and update commands.
/// </summary>
public static class ReminderDataFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the reminder data.
    /// </summary>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The data.</returns>
    public static ReminderData ToDataFromResource(SaveReminderResource resource) =>
        new(resource.RelatedRecordId, Enum.Parse<ReminderType>(resource.Type), resource.Message,
            resource.ScheduledAt!.Value, Enum.Parse<ReminderStatus>(resource.Status));
}
