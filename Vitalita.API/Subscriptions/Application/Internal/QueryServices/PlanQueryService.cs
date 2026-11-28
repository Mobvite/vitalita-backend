using Vitalita.API.Subscriptions.Application.Services;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Queries;
using Vitalita.API.Subscriptions.Domain.Repositories;

namespace Vitalita.API.Subscriptions.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="Plan" /> queries (public catalog).
/// </summary>
/// <param name="planRepository">Plan repository.</param>
public class PlanQueryService(IPlanRepository planRepository) : IPlanQueryService
{
    /// <inheritdoc />
    public Task<IReadOnlyList<Plan>> Handle(GetAllPlansQuery query, CancellationToken cancellationToken = default) =>
        planRepository.FindAllAsync(query.Active, cancellationToken);

    /// <inheritdoc />
    public Task<Plan?> Handle(GetPlanByIdQuery query, CancellationToken cancellationToken = default) =>
        planRepository.FindByIdAsync(query.Id, cancellationToken);
}
