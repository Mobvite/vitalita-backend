using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Monitoring.Domain.Model.Commands;

/// <summary>
///     Command to record a care activity.
/// </summary>
/// <param name="Requester">The authenticated user (the author).</param>
/// <param name="OlderAdultId">Older adult of the record.</param>
/// <param name="Data">The record data.</param>
public record CreateCareActivityCommand(Requester Requester, int OlderAdultId, CareActivityData Data);
