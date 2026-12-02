using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Queries;

/// <summary>
///     Query to list the care activities of an older adult.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult identifier.</param>
/// <param name="ActivityType">Optional filter by activity type.</param>
public record GetCareActivitiesByOlderAdultIdQuery(Requester Requester, int OlderAdultId,
    CareActivityType? ActivityType);
