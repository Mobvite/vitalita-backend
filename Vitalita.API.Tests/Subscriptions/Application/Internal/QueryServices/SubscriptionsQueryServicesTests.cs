using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Domain.Model.Queries;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Tests.Subscriptions.Fakes;
using W = Vitalita.API.Tests.Subscriptions.Fakes.SubscriptionsWorld;

namespace Vitalita.API.Tests.Subscriptions.Application.Internal.QueryServices;

public class SubscriptionsQueryServicesTests
{
    private readonly SubscriptionsWorld _world = new();

    private static TError FailureOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Failure>(result).Error;

    private static TValue SuccessOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Success>(result).Value;

    [Fact]
    public async Task Plans_CanBeFilteredByActive()
    {
        var all = await _world.PlanQueries().Handle(new GetAllPlansQuery(null));
        var active = await _world.PlanQueries().Handle(new GetAllPlansQuery(true));

        Assert.Equal(6, all.Count);
        Assert.Equal([1, 2, 3, 4, 5], active.Select(plan => plan.Id));
    }

    [Fact]
    public async Task Subscriptions_AreOnlyVisibleToTheirOwner_AndShowExpiry()
    {
        var pro = SuccessOf(await _world.SubscriptionCommands()
            .Handle(new CreateSubscriptionCommand(W.User, null, W.ProMonthlyPlan)));
        SuccessOf(await _world.PaymentCommands().Handle(new CreatePaymentCommand(W.User, pro.Id, W.CardToken())));
        var queries = _world.SubscriptionQueries();

        Assert.Equal(SubscriptionsQueryError.Forbidden,
            FailureOf(await queries.Handle(new GetSubscriptionsByUserIdQuery(W.OtherUser, W.User.UserId))));
        Assert.Equal(SubscriptionsQueryError.Forbidden,
            FailureOf(await queries.Handle(new GetSubscriptionByIdQuery(W.OtherUser, pro.Id))));
        Assert.Equal(SubscriptionsQueryError.NotFound,
            FailureOf(await queries.Handle(new GetSubscriptionByIdQuery(W.User, 99))));
        Assert.Empty(SuccessOf(await queries.Handle(new GetSubscriptionsByUserIdQuery(W.OtherUser, null))));

        _world.Clock.UtcNow = W.Now.AddMonths(1).AddMinutes(1);
        var mine = SuccessOf(await queries.Handle(new GetSubscriptionsByUserIdQuery(W.User, W.User.UserId)));

        Assert.Equal(SubscriptionStatus.Expired, Assert.Single(mine).Status);
    }

    [Fact]
    public async Task Payments_AreOnlyVisibleForOwnSubscriptions()
    {
        var mine = SuccessOf(await _world.SubscriptionCommands()
            .Handle(new CreateSubscriptionCommand(W.User, null, W.ProMonthlyPlan)));
        var theirs = SuccessOf(await _world.SubscriptionCommands()
            .Handle(new CreateSubscriptionCommand(W.OtherUser, null, W.ProMonthlyPlan)));
        var payment = SuccessOf(await _world.PaymentCommands()
            .Handle(new CreatePaymentCommand(W.User, mine.Id, W.CardToken())));
        var queries = _world.PaymentQueries();

        Assert.Single(SuccessOf(await queries.Handle(new GetPaymentsBySubscriptionIdsQuery(W.User, [mine.Id]))));
        Assert.Single(SuccessOf(await queries.Handle(new GetPaymentsBySubscriptionIdsQuery(W.User, []))));
        Assert.Empty(SuccessOf(await queries.Handle(new GetPaymentsBySubscriptionIdsQuery(W.OtherUser, []))));
        Assert.Equal(SubscriptionsQueryError.Forbidden, FailureOf(await queries.Handle(
            new GetPaymentsBySubscriptionIdsQuery(W.User, [mine.Id, theirs.Id]))));
        Assert.Equal(SubscriptionsQueryError.Forbidden,
            FailureOf(await queries.Handle(new GetPaymentByIdQuery(W.OtherUser, payment.Id))));
        Assert.Equal(payment, SuccessOf(await queries.Handle(new GetPaymentByIdQuery(W.User, payment.Id))));
    }
}
