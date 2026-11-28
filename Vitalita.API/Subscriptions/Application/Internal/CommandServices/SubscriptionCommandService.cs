using Microsoft.EntityFrameworkCore;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Repositories;
using Vitalita.API.Shared.Domain.Services;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Application.Internal.Policies;
using Vitalita.API.Subscriptions.Application.Services;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Domain.Model.Exceptions;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Domain.Repositories;

namespace Vitalita.API.Subscriptions.Application.Internal.CommandServices;

/// <summary>
///     Application service that handles the <see cref="Subscription" /> commands.
/// </summary>
/// <remarks>
///     A user only creates and changes their own subscriptions. The free plan is active at once (and replaces the
///     current subscription); a paid plan stays pending until <c>POST /payments</c> approves a charge. There is no
///     delete: a subscription is cancelled with a status change.
/// </remarks>
/// <param name="subscriptionRepository">Subscription repository.</param>
/// <param name="planRepository">Plan repository.</param>
/// <param name="singleCurrentPolicy">Cancels the other subscriptions when one becomes active.</param>
/// <param name="clock">Clock.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class SubscriptionCommandService(
    ISubscriptionRepository subscriptionRepository,
    IPlanRepository planRepository,
    SingleCurrentSubscriptionPolicy singleCurrentPolicy,
    IClock clock,
    IUnitOfWork unitOfWork,
    ILogger<SubscriptionCommandService> logger)
    : ISubscriptionCommandService
{
    /// <inheritdoc />
    public async Task<Result<Subscription, SubscriptionCommandError>> Handle(CreateSubscriptionCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.UserId is { } userId && userId != command.Requester.UserId)
            return Fail(SubscriptionCommandError.Forbidden);

        var plan = await planRepository.FindByIdAsync(command.PlanId, cancellationToken);
        if (plan is null) return Fail(SubscriptionCommandError.PlanNotFound);
        if (!plan.Active) return Fail(SubscriptionCommandError.PlanNotAvailable);

        var subscription = new Subscription(command.Requester.UserId, plan, clock.UtcNow);
        try
        {
            if (subscription.Status == SubscriptionStatus.Active)
                await singleCurrentPolicy.CancelOthersAsync(subscription, cancellationToken);
            await subscriptionRepository.AddAsync(subscription, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Subscription {SubscriptionId} to plan {PlanId} created for user {UserId} ({Status})",
                subscription.Id, subscription.PlanId, subscription.UserId, subscription.Status);
            return new Result<Subscription, SubscriptionCommandError>.Success(subscription);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while creating a subscription");
            return Fail(SubscriptionCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<Subscription, SubscriptionCommandError>> Handle(UpdateSubscriptionStatusCommand command,
        CancellationToken cancellationToken = default)
    {
        var subscription = await subscriptionRepository.FindByIdAsync(command.Id, cancellationToken);
        if (subscription is null) return Fail(SubscriptionCommandError.NotFound);
        if (subscription.UserId != command.Requester.UserId) return Fail(SubscriptionCommandError.Forbidden);
        if ((command.UserId is { } userId && userId != subscription.UserId) ||
            (command.PlanId is { } planId && planId != subscription.PlanId))
            return Fail(SubscriptionCommandError.OwnerOrPlanChangeNotAllowed);

        try
        {
            subscription.ChangeStatus(command.Status, clock.UtcNow);
        }
        catch (InvalidSubscriptionStatusTransitionException)
        {
            return Fail(SubscriptionCommandError.InvalidStatusTransition);
        }

        try
        {
            subscriptionRepository.Update(subscription);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Subscription {SubscriptionId} is now {Status}", subscription.Id, subscription.Status);
            return new Result<Subscription, SubscriptionCommandError>.Success(subscription);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating subscription {SubscriptionId}", command.Id);
            return Fail(SubscriptionCommandError.UnexpectedError);
        }
    }

    private static Result<Subscription, SubscriptionCommandError> Fail(SubscriptionCommandError error) =>
        new Result<Subscription, SubscriptionCommandError>.Failure(error);
}
