using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Queries;

/// <summary>
///     Query to list every care activity (administrators only).
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="ActivityType">Optional filter by activity type.</param>
public record GetAllCareActivitiesQuery(Requester Requester, CareActivityType? ActivityType);
