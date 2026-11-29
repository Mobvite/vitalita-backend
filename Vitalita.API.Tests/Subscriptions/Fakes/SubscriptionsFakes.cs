using Microsoft.Extensions.Logging.Abstractions;
using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Services;
using Vitalita.API.Subscriptions.Application.Internal.CommandServices;
using Vitalita.API.Subscriptions.Application.Internal.OutboundServices;
using Vitalita.API.Subscriptions.Application.Internal.Policies;
using Vitalita.API.Subscriptions.Application.Internal.QueryServices;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Domain.Repositories;
using Vitalita.API.Subscriptions.Infrastructure.Persistence.EFC.Configuration.Extensions;
using Vitalita.API.Tests.IAM.Fakes;
using Vitalita.API.Tests.Profiles.Fakes;

namespace Vitalita.API.Tests.Subscriptions.Fakes;

/// <summary>Plan catalog in memory, with the same five plans as the migration.</summary>
internal sealed class InMemoryPlanRepository : IPlanRepository
{
    private readonly List<Plan> _plans =
    [
        ..ModelBuilderExtensions.SeedPlans,
        new(6, "Legacy", PlanType.Pro, 9.90m, BillingPeriod.Monthly, 1, 1, 10, false, false, active: false)
    ];

    public Task AddAsync(Plan entity, CancellationToken cancellationToken = default)
    {
        _plans.Add(entity);
        return Task.CompletedTask;
    }

    public Task<Plan?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_plans.FirstOrDefault(plan => plan.Id == id));

    public void Update(Plan entity)
    {
    }

    public void Remove(Plan entity) => _plans.Remove(entity);

    public Task<IEnumerable<Plan>> ListAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IEnumerable<Plan>>(_plans.ToList());

    public Task<IReadOnlyList<Plan>> FindAllAsync(bool? active = null, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Plan>>(_plans.Where(plan => active is null || plan.Active == active)
            .OrderBy(plan => plan.Id).ToList());
}

internal sealed class InMemorySubscriptionRepository : InMemoryRepository<Subscription>, ISubscriptionRepository
{
    public Task<IReadOnlyList<Subscription>> FindByUserIdAsync(int userId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Subscription>>(Items.Where(item => item.UserId == userId).ToList());
}

internal sealed class InMemoryPaymentRepository : InMemoryRepository<Payment>, IPaymentRepository
{
    public Task<IReadOnlyList<Payment>> FindBySubscriptionIdsAsync(IReadOnlyCollection<int> subscriptionIds,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Payment>>(Items.Where(item => subscriptionIds.Contains(item.SubscriptionId))
            .OrderByDescending(item => item.PaidAt).ToList());
}

/// <summary>
///     Payment gateway for the tests: it records every request and answers with the configured result.
/// </summary>
internal sealed class FakePaymentGateway : IPaymentGateway
{
    public List<ChargeRequest> Requests { get; } = [];

    public ChargeResult NextResult { get; set; } = ChargeResult.Approved("chr_test_approved");

    public Task<ChargeResult> ChargeAsync(ChargeRequest request, CancellationToken cancellationToken = default)
    {
        Requests.Add(request);
        return Task.FromResult(NextResult);
    }
}

/// <summary>Clock that the tests can move forward.</summary>
internal sealed class MutableClock(DateTime utcNow) : IClock
{
    public DateTime UtcNow { get; set; } = utcNow;
}

/// <summary>
///     Subscriptions world in memory. Users 1 and 2 are caregivers; plans are the seeded catalog plus an inactive plan 6.
/// </summary>
internal sealed class SubscriptionsWorld
{
    public const int FreemiumPlan = 1;
    public const int ProMonthlyPlan = 2;
    public const int ProAnnualPlan = 3;
    public const int AgencyMonthlyPlan = 4;
    public const int InactivePlan = 6;

    public static readonly DateTime Now = new(2026, 11, 27, 15, 0, 0, DateTimeKind.Utc);

    public InMemoryPlanRepository Plans { get; } = new();
    public InMemorySubscriptionRepository Subscriptions { get; } = new();
    public InMemoryPaymentRepository Payments { get; } = new();
    public FakePaymentGateway Gateway { get; } = new();
    public FakeUnitOfWork UnitOfWork { get; } = new();
    public MutableClock Clock { get; } = new(Now);

    public static Requester User => new(1, Requester.CaregiverRole, "andrea@vitalita.test");
    public static Requester OtherUser => new(2, Requester.CaregiverRole, "bruno@vitalita.test");
    public static Requester Admin => new(99, Requester.AdminRole, "admin@vitalita.test");

    public SingleCurrentSubscriptionPolicy Policy => new(Subscriptions);

    public SubscriptionCommandService SubscriptionCommands() =>
        new(Subscriptions, Plans, Policy, Clock, UnitOfWork, NullLogger<SubscriptionCommandService>.Instance);

    public PaymentCommandService PaymentCommands() =>
        new(Payments, Subscriptions, Plans, Gateway, Policy, Clock, UnitOfWork,
            NullLogger<PaymentCommandService>.Instance);

    public SubscriptionQueryService SubscriptionQueries() => new(Subscriptions, Clock);

    public PaymentQueryService PaymentQueries() => new(Payments, Subscriptions);

    public PlanQueryService PlanQueries() => new(Plans);

    public static PaymentToken CardToken(string value = "tkn_test_0CjjdWhFpEAZlxlz") =>
        new(value, PaymentMethod.CreditCard);

    public static PaymentToken YapeToken(string value = "ype_test_8gV2vLmQ1sXa") => new(value, PaymentMethod.Yape);
}
