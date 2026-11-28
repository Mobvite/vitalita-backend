using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Tests.Subscriptions.Fakes;
using W = Vitalita.API.Tests.Subscriptions.Fakes.SubscriptionsWorld;

namespace Vitalita.API.Tests.Subscriptions.Application.Internal.CommandServices;

public class SubscriptionCommandServiceTests
{
    private readonly SubscriptionsWorld _world = new();

    private static TError FailureOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Failure>(result).Error;

    private static TValue SuccessOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Success>(result).Value;

    [Fact]
    public async Task Create_FreePlan_IsActiveAndCancelsTheOtherCurrentSubscriptions()
    {
        var service = _world.SubscriptionCommands();
        var pending = SuccessOf(await service.Handle(new CreateSubscriptionCommand(W.User, null, W.ProMonthlyPlan)));
        var other = SuccessOf(await service.Handle(new CreateSubscriptionCommand(W.OtherUser, null, W.FreemiumPlan)));

        var free = SuccessOf(await service.Handle(new CreateSubscriptionCommand(W.User, W.User.UserId, W.FreemiumPlan)));

        Assert.Equal(SubscriptionStatus.Active, free.Status);
        Assert.Null(free.EndDate);
        Assert.Equal(W.Now, free.StartDate);
        Assert.Equal(SubscriptionStatus.Cancelled, pending.Status);
        Assert.Equal(SubscriptionStatus.Active, other.Status);
    }

    [Fact]
    public async Task Create_PaidPlan_IsPendingAndKeepsTheCurrentPlan()
    {
        var service = _world.SubscriptionCommands();
        var free = SuccessOf(await service.Handle(new CreateSubscriptionCommand(W.User, null, W.FreemiumPlan)));

        var pro = SuccessOf(await service.Handle(new CreateSubscriptionCommand(W.User, null, W.ProMonthlyPlan)));

        Assert.Equal(SubscriptionStatus.Pending, pro.Status);
        Assert.Equal(W.User.UserId, pro.UserId);
        Assert.Equal(SubscriptionStatus.Active, free.Status);
        Assert.Equal(2, _world.UnitOfWork.CompleteCalls);
    }

    [Fact]
    public async Task Create_Rules()
    {
        var service = _world.SubscriptionCommands();

        Assert.Equal(SubscriptionCommandError.Forbidden,
            FailureOf(await service.Handle(new CreateSubscriptionCommand(W.User, W.OtherUser.UserId, W.ProMonthlyPlan))));
        Assert.Equal(SubscriptionCommandError.PlanNotFound,
            FailureOf(await service.Handle(new CreateSubscriptionCommand(W.User, null, 999))));
        Assert.Equal(SubscriptionCommandError.PlanNotAvailable,
            FailureOf(await service.Handle(new CreateSubscriptionCommand(W.User, null, W.InactivePlan))));
        Assert.Empty(_world.Subscriptions.All);
    }

    [Fact]
    public async Task UpdateStatus_Cancels_OnlyForTheOwner()
    {
        var subscription = SuccessOf(await _world.SubscriptionCommands()
            .Handle(new CreateSubscriptionCommand(W.User, null, W.ProMonthlyPlan)));
        var service = _world.SubscriptionCommands();

        Assert.Equal(SubscriptionCommandError.NotFound, FailureOf(await service.Handle(
            new UpdateSubscriptionStatusCommand(99, W.User, SubscriptionStatus.Cancelled))));
        Assert.Equal(SubscriptionCommandError.Forbidden, FailureOf(await service.Handle(
            new UpdateSubscriptionStatusCommand(subscription.Id, W.OtherUser, SubscriptionStatus.Cancelled))));
        Assert.Equal(SubscriptionCommandError.Forbidden, FailureOf(await service.Handle(
            new UpdateSubscriptionStatusCommand(subscription.Id, W.Admin, SubscriptionStatus.Cancelled))));
        Assert.Equal(SubscriptionCommandError.OwnerOrPlanChangeNotAllowed, FailureOf(await service.Handle(
            new UpdateSubscriptionStatusCommand(subscription.Id, W.User, SubscriptionStatus.Cancelled,
                PlanId: W.AgencyMonthlyPlan))));
        Assert.Equal(SubscriptionCommandError.InvalidStatusTransition, FailureOf(await service.Handle(
            new UpdateSubscriptionStatusCommand(subscription.Id, W.User, SubscriptionStatus.Active))));
        Assert.Equal(SubscriptionStatus.Pending, subscription.Status);

        var cancelled = SuccessOf(await service.Handle(new UpdateSubscriptionStatusCommand(subscription.Id, W.User,
            SubscriptionStatus.Cancelled, W.User.UserId, W.ProMonthlyPlan)));

        Assert.Equal(SubscriptionStatus.Cancelled, cancelled.Status);
    }
}
