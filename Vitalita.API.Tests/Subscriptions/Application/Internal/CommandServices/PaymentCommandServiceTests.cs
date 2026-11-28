using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Application.Internal.OutboundServices;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Tests.Subscriptions.Fakes;
using W = Vitalita.API.Tests.Subscriptions.Fakes.SubscriptionsWorld;

namespace Vitalita.API.Tests.Subscriptions.Application.Internal.CommandServices;

public class PaymentCommandServiceTests
{
    private readonly SubscriptionsWorld _world = new();

    private static TValue SuccessOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Success>(result).Value;

    private static PaymentCommandFailure FailureOf(Result<Payment, PaymentCommandFailure> result) =>
        Assert.IsType<Result<Payment, PaymentCommandFailure>.Failure>(result).Error;

    private async Task<Subscription> Subscribe(int planId, Requester? requester = null) =>
        SuccessOf(await _world.SubscriptionCommands()
            .Handle(new CreateSubscriptionCommand(requester ?? W.User, null, planId)));

    private Task<Result<Payment, PaymentCommandFailure>> Pay(int subscriptionId, PaymentToken? token = null,
        Requester? requester = null) =>
        _world.PaymentCommands().Handle(new CreatePaymentCommand(requester ?? W.User, subscriptionId,
            token ?? W.CardToken()));

    [Fact]
    public async Task ApprovedPayment_ChargesThePlanPrice_AndActivatesTheSubscription()
    {
        var free = await Subscribe(W.FreemiumPlan);
        var pro = await Subscribe(W.ProMonthlyPlan);
        _world.Gateway.NextResult = ChargeResult.Approved("chr_test_Fx8VcQ1pOyu2Lqhd");

        var payment = SuccessOf(await Pay(pro.Id));

        var request = Assert.Single(_world.Gateway.Requests);
        Assert.Equal(1990, request.AmountInCents);
        Assert.Equal("PEN", request.CurrencyCode);
        Assert.Equal(W.User.Email, request.Email);
        Assert.Equal(pro.Id, request.SubscriptionId);
        Assert.Equal("tkn_test_0CjjdWhFpEAZlxlz", request.Token.Value);

        Assert.Equal(PaymentStatus.Approved, payment.Status);
        Assert.Equal(19.90m, payment.Amount);
        Assert.Equal(PaymentMethod.CreditCard, payment.PaymentMethod);
        Assert.Equal("chr_test_Fx8VcQ1pOyu2Lqhd", payment.TransactionId);
        Assert.Equal(W.Now, payment.PaidAt);
        Assert.Single(_world.Payments.All);

        Assert.Equal(SubscriptionStatus.Active, pro.Status);
        Assert.Equal(W.Now.AddMonths(1), pro.EndDate);
        Assert.Equal(SubscriptionStatus.Cancelled, free.Status);
    }

    [Theory]
    [InlineData(W.ProAnnualPlan, 19900, "199")]
    [InlineData(W.AgencyMonthlyPlan, 5990, "59.90")]
    [InlineData(5, 59900, "599")]
    public async Task Amount_IsAlwaysComputedFromThePlan(int planId, int cents, string price)
    {
        var amount = decimal.Parse(price, System.Globalization.CultureInfo.InvariantCulture);
        var subscription = await Subscribe(planId);

        var payment = SuccessOf(await Pay(subscription.Id, W.YapeToken()));

        Assert.Equal(cents, Assert.Single(_world.Gateway.Requests).AmountInCents);
        Assert.Equal(amount, payment.Amount);
        Assert.Equal(PaymentMethod.Yape, payment.PaymentMethod);
    }

    [Fact]
    public async Task AnnualPlan_IsActiveForOneYear()
    {
        var subscription = await Subscribe(W.ProAnnualPlan);

        SuccessOf(await Pay(subscription.Id));

        Assert.Equal(W.Now.AddYears(1), subscription.EndDate);
    }

    [Fact]
    public async Task RejectedPayment_IsRecorded_AndNothingElseChanges()
    {
        var free = await Subscribe(W.FreemiumPlan);
        var pro = await Subscribe(W.ProMonthlyPlan);
        _world.Gateway.NextResult = ChargeResult.Declined("chr_test_declined",
            "Su tarjeta no tiene fondos suficientes.", "insufficient_funds");

        var failure = FailureOf(await Pay(pro.Id));

        Assert.Equal(PaymentCommandError.Declined, failure.Error);
        Assert.Equal("Su tarjeta no tiene fondos suficientes.", failure.GatewayMessage);
        var rejected = Assert.Single(_world.Payments.All);
        Assert.Same(rejected, failure.Payment);
        Assert.Equal(PaymentStatus.Rejected, rejected.Status);
        Assert.Equal(19.90m, rejected.Amount);
        Assert.Equal("chr_test_declined", rejected.TransactionId);
        Assert.Equal(SubscriptionStatus.Pending, pro.Status);
        Assert.Null(pro.EndDate);
        Assert.Equal(SubscriptionStatus.Active, free.Status);
    }

    [Fact]
    public async Task GatewayUnavailable_RecordsNothing()
    {
        var pro = await Subscribe(W.ProMonthlyPlan);
        var saves = _world.UnitOfWork.CompleteCalls;
        _world.Gateway.NextResult = ChargeResult.Unavailable("timeout");

        var failure = FailureOf(await Pay(pro.Id));

        Assert.Equal(PaymentCommandError.GatewayUnavailable, failure.Error);
        Assert.Empty(_world.Payments.All);
        Assert.Equal(SubscriptionStatus.Pending, pro.Status);
        Assert.Equal(saves, _world.UnitOfWork.CompleteCalls);
    }

    [Fact]
    public async Task Renewal_ExtendsTheCurrentPeriod()
    {
        var pro = await Subscribe(W.ProMonthlyPlan);
        SuccessOf(await Pay(pro.Id));
        _world.Clock.UtcNow = W.Now.AddDays(25);

        SuccessOf(await Pay(pro.Id));

        Assert.Equal(W.Now.AddMonths(2), pro.EndDate);
        Assert.Equal(2, _world.Payments.All.Count);
    }

    [Fact]
    public async Task Rules_AreCheckedBeforeCallingTheGateway()
    {
        var free = await Subscribe(W.FreemiumPlan);
        var pro = await Subscribe(W.ProMonthlyPlan);
        var cancelled = await Subscribe(W.AgencyMonthlyPlan);
        cancelled.Cancel();

        Assert.Equal(PaymentCommandError.Forbidden, FailureOf(await Pay(999)).Error);
        Assert.Equal(PaymentCommandError.Forbidden, FailureOf(await Pay(pro.Id, requester: W.OtherUser)).Error);
        Assert.Equal(PaymentCommandError.Forbidden, FailureOf(await Pay(pro.Id, requester: W.Admin)).Error);
        Assert.Equal(PaymentCommandError.PlanIsFree, FailureOf(await Pay(free.Id)).Error);
        Assert.Equal(PaymentCommandError.SubscriptionNotPayable, FailureOf(await Pay(cancelled.Id)).Error);
        Assert.Equal(PaymentCommandError.CustomerEmailMissing,
            FailureOf(await Pay(pro.Id, requester: W.User with { Email = null })).Error);

        Assert.Empty(_world.Gateway.Requests);
        Assert.Empty(_world.Payments.All);
    }
}
