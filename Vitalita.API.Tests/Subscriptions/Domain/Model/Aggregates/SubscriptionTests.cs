using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Exceptions;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace Vitalita.API.Tests.Subscriptions.Domain.Model.Aggregates;

public class SubscriptionTests
{
    private static readonly DateTime Now = new(2026, 11, 27, 15, 0, 0, DateTimeKind.Utc);
    private static readonly Plan Freemium = ModelBuilderExtensions.SeedPlans[0];
    private static readonly Plan ProMonthly = ModelBuilderExtensions.SeedPlans[1];
    private static readonly Plan ProAnnual = ModelBuilderExtensions.SeedPlans[2];

    [Fact]
    public void NewFreeSubscription_IsActiveWithoutEndDate()
    {
        var subscription = new Subscription(1, Freemium, Now);

        Assert.Equal(SubscriptionStatus.Active, subscription.Status);
        Assert.Null(subscription.EndDate);
        Assert.Equal(Now, subscription.StartDate);
        Assert.False(subscription.ExpireIfDue(Now.AddYears(10)));
    }

    [Fact]
    public void NewPaidSubscription_IsPendingUntilPaid()
    {
        var subscription = new Subscription(1, ProMonthly, Now);

        Assert.Equal(SubscriptionStatus.Pending, subscription.Status);
        Assert.Null(subscription.EndDate);
        Assert.True(subscription.IsCurrent);
    }

    [Fact]
    public void RegisterApprovedPayment_ActivatesForTheBillingPeriod()
    {
        var monthly = new Subscription(1, ProMonthly, Now.AddMinutes(-5));
        var annual = new Subscription(1, ProAnnual, Now.AddMinutes(-5));

        monthly.RegisterApprovedPayment(ProMonthly, Now);
        annual.RegisterApprovedPayment(ProAnnual, Now);

        Assert.Equal(SubscriptionStatus.Active, monthly.Status);
        Assert.Equal(Now, monthly.StartDate);
        Assert.Equal(Now.AddMonths(1), monthly.EndDate);
        Assert.Equal(Now.AddYears(1), annual.EndDate);
    }

    [Fact]
    public void RegisterApprovedPayment_OnActiveSubscription_ExtendsFromTheCurrentEndDate()
    {
        var subscription = new Subscription(1, ProMonthly, Now);
        subscription.RegisterApprovedPayment(ProMonthly, Now);

        subscription.RegisterApprovedPayment(ProMonthly, Now.AddDays(20));

        Assert.Equal(Now, subscription.StartDate);
        Assert.Equal(Now.AddMonths(2), subscription.EndDate);
    }

    [Fact]
    public void ExpiredSubscription_IsReactivatedFromThePaymentInstant()
    {
        var subscription = new Subscription(1, ProMonthly, Now);
        subscription.RegisterApprovedPayment(ProMonthly, Now);
        var later = Now.AddMonths(3);

        Assert.True(subscription.ExpireIfDue(later));
        Assert.Equal(SubscriptionStatus.Expired, subscription.Status);

        subscription.RegisterApprovedPayment(ProMonthly, later);

        Assert.Equal(SubscriptionStatus.Active, subscription.Status);
        Assert.Equal(later, subscription.StartDate);
        Assert.Equal(later.AddMonths(1), subscription.EndDate);
    }

    [Fact]
    public void ChangeStatus_OnlyAcceptsCancelledOrTheCurrentStatus()
    {
        var subscription = new Subscription(1, ProMonthly, Now);

        subscription.ChangeStatus(SubscriptionStatus.Pending, Now);
        Assert.Equal(SubscriptionStatus.Pending, subscription.Status);
        Assert.Throws<InvalidSubscriptionStatusTransitionException>(() =>
            subscription.ChangeStatus(SubscriptionStatus.Active, Now));
        Assert.Throws<InvalidSubscriptionStatusTransitionException>(() =>
            subscription.ChangeStatus(SubscriptionStatus.Expired, Now));

        subscription.ChangeStatus(SubscriptionStatus.Cancelled, Now);
        Assert.Equal(SubscriptionStatus.Cancelled, subscription.Status);
        Assert.False(subscription.IsCurrent);
        Assert.Throws<InvalidSubscriptionStatusTransitionException>(() =>
            subscription.ChangeStatus(SubscriptionStatus.Active, Now));
    }

    [Fact]
    public void EnsurePayable_RejectsCancelledFreeAndOtherPlans()
    {
        var cancelled = new Subscription(1, ProMonthly, Now);
        cancelled.Cancel();

        Assert.Throws<SubscriptionNotPayableException>(() => cancelled.EnsurePayable(ProMonthly, Now));
        Assert.Throws<SubscriptionNotPayableException>(() =>
            new Subscription(1, Freemium, Now).EnsurePayable(Freemium, Now));
        Assert.Throws<ArgumentException>(() => new Subscription(1, ProMonthly, Now).EnsurePayable(ProAnnual, Now));
    }

    [Fact]
    public void Constructor_RejectsInvalidUser()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Subscription(0, ProMonthly, Now));
    }
}
