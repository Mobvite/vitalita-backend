using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.Resources;
using Vitalita.API.Subscriptions.Application.Errors;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Transform;

/// <summary>
///     Converts the Subscriptions application errors into RFC 7807 responses with localized titles.
/// </summary>
/// <remarks>
///     A declined charge is <c>402 Payment Required</c>: its <c>detail</c> (and so the <c>message</c> extension read by
///     the frontend) is the message for the customer given by Culqi, and the <c>payment</c> extension carries the
///     recorded <c>Rejected</c> payment.
/// </remarks>
public static class ActionResultFromSubscriptionsErrorAssembler
{
    /// <summary>Name of the extension with the rejected payment.</summary>
    public const string PaymentExtension = "payment";

    /// <summary>Converts a query error into <c>403</c> or <c>404</c>.</summary>
    public static ActionResult ToActionResult(SubscriptionsQueryError error, string notFoundKey,
        ControllerBase controller, IStringLocalizer<SharedResource> localizer) =>
        error == SubscriptionsQueryError.NotFound
            ? Problem(controller, StatusCodes.Status404NotFound, localizer[notFoundKey])
            : Forbidden(controller, localizer);

    /// <summary>Converts a subscription command error into <c>400</c>, <c>403</c>, <c>404</c>, <c>409</c> or <c>500</c>.</summary>
    public static ActionResult ToActionResult(SubscriptionCommandError error, ControllerBase controller,
        IStringLocalizer<SharedResource> localizer) =>
        error switch
        {
            SubscriptionCommandError.NotFound =>
                Problem(controller, StatusCodes.Status404NotFound, localizer["SubscriptionNotFound"]),
            SubscriptionCommandError.Forbidden => Forbidden(controller, localizer),
            SubscriptionCommandError.PlanNotFound =>
                Problem(controller, StatusCodes.Status404NotFound, localizer["PlanNotFound"]),
            SubscriptionCommandError.PlanNotAvailable =>
                Problem(controller, StatusCodes.Status409Conflict, localizer["PlanNotAvailable"]),
            SubscriptionCommandError.OwnerOrPlanChangeNotAllowed =>
                Problem(controller, StatusCodes.Status409Conflict, localizer["SubscriptionOwnerOrPlanChangeNotAllowed"]),
            SubscriptionCommandError.InvalidStatusTransition =>
                Problem(controller, StatusCodes.Status409Conflict, localizer["SubscriptionStatusTransitionNotAllowed"]),
            _ => ServerError(controller, localizer)
        };

    /// <summary>
    ///     Converts a payment failure into <c>400</c>, <c>402</c>, <c>403</c>, <c>409</c>, <c>500</c> or <c>502</c>.
    /// </summary>
    /// <param name="failure">The failure.</param>
    /// <param name="controller">The controller that handles the request.</param>
    /// <param name="localizer">The localizer.</param>
    /// <returns>The problem response.</returns>
    public static ActionResult ToActionResult(PaymentCommandFailure failure, ControllerBase controller,
        IStringLocalizer<SharedResource> localizer)
    {
        switch (failure.Error)
        {
            case PaymentCommandError.Declined:
                var rejected = controller.Problem(statusCode: StatusCodes.Status402PaymentRequired,
                    title: localizer["PaymentRejectedTitle"].Value,
                    detail: string.IsNullOrWhiteSpace(failure.GatewayMessage)
                        ? localizer["PaymentRejectedDetail"].Value
                        : failure.GatewayMessage);
                if (failure.Payment is not null && rejected.Value is ProblemDetails problem)
                    problem.Extensions[PaymentExtension] =
                        PaymentResourceFromEntityAssembler.ToResourceFromEntity(failure.Payment);
                return rejected;
            case PaymentCommandError.Forbidden:
                return Forbidden(controller, localizer);
            case PaymentCommandError.PlanIsFree:
                return Problem(controller, StatusCodes.Status409Conflict, localizer["PaymentPlanIsFree"]);
            case PaymentCommandError.SubscriptionNotPayable:
                return Problem(controller, StatusCodes.Status409Conflict, localizer["SubscriptionNotPayable"]);
            case PaymentCommandError.CustomerEmailMissing:
                return Problem(controller, StatusCodes.Status400BadRequest, localizer["PaymentCustomerEmailMissing"]);
            case PaymentCommandError.GatewayUnavailable:
                return controller.Problem(statusCode: StatusCodes.Status502BadGateway,
                    title: localizer["PaymentGatewayUnavailableTitle"].Value,
                    detail: localizer["PaymentGatewayUnavailableDetail"].Value);
            default:
                return ServerError(controller, localizer);
        }
    }

    /// <summary>
    ///     Creates the <c>400</c> response for a token that does not match the payment method.
    /// </summary>
    public static ActionResult PaymentMethodMismatch(ControllerBase controller,
        IStringLocalizer<SharedResource> localizer) =>
        FieldProblem(controller, "token", localizer["PaymentMethodMismatch"]);

    private static ObjectResult Forbidden(ControllerBase controller, IStringLocalizer<SharedResource> localizer) =>
        Problem(controller, StatusCodes.Status403Forbidden, localizer["SubscriptionsAccessForbidden"]);

    private static ObjectResult Problem(ControllerBase controller, int statusCode, LocalizedString title) =>
        controller.Problem(statusCode: statusCode, title: title.Value);

    private static ActionResult FieldProblem(ControllerBase controller, string field, LocalizedString message)
    {
        controller.ModelState.AddModelError(field, message.Value);
        return controller.ValidationProblem(controller.ModelState);
    }

    private static ObjectResult ServerError(ControllerBase controller, IStringLocalizer<SharedResource> localizer) =>
        controller.Problem(statusCode: StatusCodes.Status500InternalServerError,
            title: localizer["UnexpectedServerError"].Value,
            detail: localizer["UnexpectedErrorProcessingRequest"].Value);
}
