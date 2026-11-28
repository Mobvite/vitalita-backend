using Microsoft.EntityFrameworkCore;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Repositories;
using Vitalita.API.Shared.Domain.Services;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Application.Internal.OutboundServices;
using Vitalita.API.Subscriptions.Application.Internal.Policies;
using Vitalita.API.Subscriptions.Application.Services;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Domain.Model.Exceptions;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Domain.Repositories;

namespace Vitalita.API.Subscriptions.Application.Internal.CommandServices;

/// <summary>
///     Application service that charges subscriptions through the <see cref="IPaymentGateway" />.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>Only the owner pays a subscription. The amount is always the plan price; the client never sends it.</description></item>
///         <item><description>Approved: the payment is recorded, the subscription becomes active (or is renewed) and the other current subscriptions of the user are cancelled, in one save.</description></item>
///         <item><description>Declined: a <c>Rejected</c> payment is recorded and the subscriptions do not change.</description></item>
///         <item><description>Gateway unavailable: nothing is charged and nothing is recorded.</description></item>
///     </list>
/// </remarks>
/// <param name="paymentRepository">Payment repository.</param>
/// <param name="subscriptionRepository">Subscription repository.</param>
/// <param name="planRepository">Plan repository.</param>
/// <param name="paymentGateway">Outbound port to the payment gateway.</param>
/// <param name="singleCurrentPolicy">Cancels the other subscriptions when one becomes active.</param>
/// <param name="clock">Clock.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class PaymentCommandService(
    IPaymentRepository paymentRepository,
    ISubscriptionRepository subscriptionRepository,
    IPlanRepository planRepository,
    IPaymentGateway paymentGateway,
    SingleCurrentSubscriptionPolicy singleCurrentPolicy,
    IClock clock,
    IUnitOfWork unitOfWork,
    ILogger<PaymentCommandService> logger)
    : IPaymentCommandService
{
    /// <inheritdoc />
    public async Task<Result<Payment, PaymentCommandFailure>> Handle(CreatePaymentCommand command,
        CancellationToken cancellationToken = default)
    {
        var subscription = await subscriptionRepository.FindByIdAsync(command.SubscriptionId, cancellationToken);
        if (subscription is null || subscription.UserId != command.Requester.UserId)
            return Fail(PaymentCommandError.Forbidden);

        var plan = await planRepository.FindByIdAsync(subscription.PlanId, cancellationToken);
        if (plan is null)
        {
            logger.LogError("Plan {PlanId} of subscription {SubscriptionId} does not exist", subscription.PlanId,
                subscription.Id);
            return Fail(PaymentCommandError.UnexpectedError);
        }

        if (plan.IsFree) return Fail(PaymentCommandError.PlanIsFree);
        try
        {
            subscription.EnsurePayable(plan, clock.UtcNow);
        }
        catch (SubscriptionNotPayableException)
        {
            return Fail(PaymentCommandError.SubscriptionNotPayable);
        }

        if (string.IsNullOrWhiteSpace(command.Requester.Email)) return Fail(PaymentCommandError.CustomerEmailMissing);

        var request = new ChargeRequest(plan.AmountInCents, SubscriptionsLimits.Currency, command.Requester.Email,
            command.Token, $"Vitalita {plan.Name} {plan.BillingPeriod}", subscription.Id);
        var charge = await paymentGateway.ChargeAsync(request, cancellationToken);
        var now = clock.UtcNow;

        switch (charge.Outcome)
        {
            case ChargeOutcome.Unavailable:
                logger.LogWarning("Payment gateway unavailable for subscription {SubscriptionId} ({Code})",
                    subscription.Id, charge.Code);
                return Fail(PaymentCommandError.GatewayUnavailable);

            case ChargeOutcome.Declined:
                var rejected = Payment.Rejected(subscription.Id, plan.Price, command.Token.Method, charge.TransactionId,
                    now);
                if (!await TrySaveAsync(rejected, charge, cancellationToken))
                    return Fail(PaymentCommandError.UnexpectedError);
                logger.LogInformation(
                    "Charge declined for subscription {SubscriptionId}: payment {PaymentId}, code {Code}",
                    subscription.Id, rejected.Id, charge.Code);
                return new Result<Payment, PaymentCommandFailure>.Failure(
                    new PaymentCommandFailure(PaymentCommandError.Declined, charge.UserMessage, rejected));
        }

        var approved = Payment.Approved(subscription.Id, plan.Price, command.Token.Method, charge.TransactionId!, now);
        subscription.RegisterApprovedPayment(plan, now);
        subscriptionRepository.Update(subscription);
        await singleCurrentPolicy.CancelOthersAsync(subscription, cancellationToken);
        if (!await TrySaveAsync(approved, charge, cancellationToken))
            return Fail(PaymentCommandError.UnexpectedError);

        logger.LogInformation(
            "Charge {TransactionId} approved for subscription {SubscriptionId}: payment {PaymentId}, active until {EndDate:O}",
            approved.TransactionId, subscription.Id, approved.Id, subscription.EndDate);
        return new Result<Payment, PaymentCommandFailure>.Success(approved);
    }

    private async Task<bool> TrySaveAsync(Payment payment, ChargeResult charge, CancellationToken cancellationToken)
    {
        try
        {
            await paymentRepository.AddAsync(payment, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex)
        {
            // The gateway already answered: an approved charge that is not saved must be reconciled by hand.
            logger.LogCritical(ex,
                "Charge {TransactionId} ({Outcome}) for subscription {SubscriptionId} could not be saved",
                charge.TransactionId, charge.Outcome, payment.SubscriptionId);
            return false;
        }
    }

    private static Result<Payment, PaymentCommandFailure> Fail(PaymentCommandError error) =>
        new Result<Payment, PaymentCommandFailure>.Failure(new PaymentCommandFailure(error));
}
