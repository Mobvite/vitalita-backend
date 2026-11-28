using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Queries;

namespace Vitalita.API.Subscriptions.Application.Services;

/// <summary>
///     Query service of the <see cref="Plan" /> aggregate (public catalog).
/// </summary>
public interface IPlanQueryService
{
    /// <summary>Lists the plans.</summary>
    Task<IReadOnlyList<Plan>> Handle(GetAllPlansQuery query, CancellationToken cancellationToken = default);

    /// <summary>Gets a plan, or <c>null</c> when it does not exist.</summary>
    Task<Plan?> Handle(GetPlanByIdQuery query, CancellationToken cancellationToken = default);
}
