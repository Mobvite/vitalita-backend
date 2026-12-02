using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.Planning.Application.Errors;
using Vitalita.API.Resources;

namespace Vitalita.API.Planning.Interfaces.REST.Transform;

/// <summary>
///     Converts the Planning application errors into RFC 7807 responses with localized titles.
/// </summary>
/// <remarks>
///     Business rule violations on a field (instant in the past, recipient without access, new status) are
///     <c>400</c> validation problems on that field, like DataAnnotations errors.
/// </remarks>
public static class ActionResultFromPlanningErrorAssembler
{
    /// <summary>
    ///     Converts a query error into <c>403</c> or <c>404</c>.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="notFoundKey">The <c>.resx</c> key of the not found title of the resource.</param>
    /// <param name="forbiddenKey">The <c>.resx</c> key of the forbidden title of the resource.</param>
    /// <param name="controller">The controller that handles the request.</param>
    /// <param name="localizer">The localizer.</param>
    /// <returns>The problem response.</returns>
    public static ActionResult ToActionResult(PlanningQueryError error, string notFoundKey, string forbiddenKey,
        ControllerBase controller, IStringLocalizer<SharedResource> localizer) =>
        error switch
        {
            PlanningQueryError.NotFound => Problem(controller, StatusCodes.Status404NotFound, localizer[notFoundKey]),
            _ => Problem(controller, StatusCodes.Status403Forbidden, localizer[forbiddenKey])
        };

    /// <summary>
    ///     Converts a reminder command error into <c>400</c>, <c>403</c>, <c>404</c>, <c>409</c> or <c>500</c>.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="controller">The controller that handles the request.</param>
    /// <param name="localizer">The localizer.</param>
    /// <returns>The problem response.</returns>
    public static ActionResult ToActionResult(ReminderCommandError error, ControllerBase controller,
        IStringLocalizer<SharedResource> localizer) =>
        error switch
        {
            ReminderCommandError.NotFound =>
                Problem(controller, StatusCodes.Status404NotFound, localizer["ReminderNotFound"]),
            ReminderCommandError.Forbidden =>
                Problem(controller, StatusCodes.Status403Forbidden, localizer["PlanningAccessForbidden"]),
            ReminderCommandError.OlderAdultNotFound =>
                Problem(controller, StatusCodes.Status400BadRequest, localizer["OlderAdultDoesNotExist"]),
            ReminderCommandError.OlderAdultChangeNotAllowed =>
                Problem(controller, StatusCodes.Status409Conflict, localizer["ReminderOlderAdultChangeNotAllowed"]),
            ReminderCommandError.ScheduledAtInPast =>
                FieldProblem(controller, "scheduledAt", localizer["ReminderScheduledAtInPast"]),
            ReminderCommandError.InvalidNewStatus =>
                FieldProblem(controller, "status", localizer["InvalidNewReminderStatus"]),
            ReminderCommandError.StatusTransitionNotAllowed =>
                Problem(controller, StatusCodes.Status409Conflict, localizer["ReminderStatusTransitionNotAllowed"]),
            _ => ServerError(controller, localizer)
        };

    /// <summary>
    ///     Converts a notification command error into <c>400</c>, <c>403</c>, <c>404</c>, <c>409</c> or <c>500</c>.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="controller">The controller that handles the request.</param>
    /// <param name="localizer">The localizer.</param>
    /// <returns>The problem response.</returns>
    public static ActionResult ToActionResult(NotificationCommandError error, ControllerBase controller,
        IStringLocalizer<SharedResource> localizer) =>
        error switch
        {
            NotificationCommandError.NotFound =>
                Problem(controller, StatusCodes.Status404NotFound, localizer["NotificationNotFound"]),
            NotificationCommandError.Forbidden =>
                Problem(controller, StatusCodes.Status403Forbidden, localizer["NotificationAccessForbidden"]),
            NotificationCommandError.OlderAdultNotFound =>
                Problem(controller, StatusCodes.Status400BadRequest, localizer["OlderAdultDoesNotExist"]),
            NotificationCommandError.RecipientWithoutAccess =>
                FieldProblem(controller, "recipientUserId", localizer["NotificationRecipientWithoutAccess"]),
            NotificationCommandError.StatusChangeNotAllowed =>
                Problem(controller, StatusCodes.Status409Conflict, localizer["NotificationStatusChangeNotAllowed"]),
            _ => ServerError(controller, localizer)
        };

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
