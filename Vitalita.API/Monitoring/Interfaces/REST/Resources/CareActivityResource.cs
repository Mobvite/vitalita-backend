using Vitalita.API.Monitoring.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Interfaces.REST.Resources;

/// <summary>
///     Care activity of an older adult.
/// </summary>
/// <param name="Id">Activity identifier.</param>
/// <param name="OlderAdultId">Older adult of the activity.</param>
/// <param name="RecordedByUserId">IAM user that recorded it (from the token).</param>
/// <param name="ActivityType">Category of the activity.</param>
/// <param name="Description">What happened.</param>
/// <param name="PerformedAt">UTC instant of the activity.</param>
/// <param name="Completed">Whether the activity was done.</param>
public record CareActivityResource(
    int Id,
    int OlderAdultId,
    int RecordedByUserId,
    CareActivityType ActivityType,
    string Description,
    DateTime PerformedAt,
    bool Completed);
