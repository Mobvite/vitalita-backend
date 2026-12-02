using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.Planning.Application.Services;
using Vitalita.API.Planning.Domain.Model.Queries;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Planning.Interfaces.REST.Resources;
using Vitalita.API.Planning.Interfaces.REST.Transform;
using Vitalita.API.Resources;
using Vitalita.API.Shared.Infrastructure.Interfaces.ASP.Security;

namespace Vitalita.API.Planning.Interfaces.REST;

/// <summary>
///     Notifications of the users about the older adults they follow (US24).
/// </summary>
/// <remarks>
///     Notifications are personal: only the recipient (or an administrator) reads them and marks them as read. The
///     caregiver in charge sends them, only to users with access to the older adult. There is no <c>DELETE</c>.
/// </remarks>
/// <param name="commandService">The notification command service.</param>
/// <param name="queryService">The notification query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Tags("Notifications")]
public class NotificationsController(
    INotificationCommandService commandService,
    INotificationQueryService queryService,
    IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    private const string NotFoundKey = "NotificationNotFound";
    private const string ForbiddenKey = "NotificationAccessForbidden";

    /// <summary>
    ///     Lists the notifications of a recipient, or every notification (administrators only).
    /// </summary>
    /// <remarks>
    ///     <para><c>?recipientUserId=</c>: the notifications of that user, newest first (<c>403</c> for another user).</para>
    ///     <para>Without <c>recipientUserId</c>: every notification, administrators only.</para>
    ///     <para><c>status</c> filters the results in both cases.</para>
    /// </remarks>
    /// <param name="recipientUserId">IAM user that receives them (the token user).</param>
    /// <param name="status">Optional filter: <c>Pending</c>, <c>Sent</c>, <c>Read</c> or <c>Failed</c>.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The matching notifications (a plain array; empty when there are none).</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<NotificationResource>), StatusCodes.Status200OK,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetNotifications([FromQuery] int? recipientUserId,
        [FromQuery] NotificationStatus? status, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = recipientUserId is { } value
            ? await queryService.Handle(new GetNotificationsByRecipientUserIdQuery(requester, value, status),
                cancellationToken)
            : await queryService.Handle(new GetAllNotificationsQuery(requester, status), cancellationToken);
        return result.Fold<ActionResult>(
            records => Ok(records.Select(NotificationResourceFromEntityAssembler.ToResourceFromEntity)),
            error => ActionResultFromPlanningErrorAssembler.ToActionResult(error, NotFoundKey, ForbiddenKey, this,
                localizer));
    }

    /// <summary>
    ///     Gets a notification by identifier.
    /// </summary>
    /// <remarks><c>404</c> when it does not exist; <c>403</c> when the requester is not its recipient.</remarks>
    /// <param name="id">Notification identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The notification.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(NotificationResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetNotificationById(int id, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetNotificationByIdQuery(requester, id), cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(NotificationResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromPlanningErrorAssembler.ToActionResult(error, NotFoundKey, ForbiddenKey, this,
                localizer));
    }

    /// <summary>
    ///     Sends a notification to a user with access to an older adult.
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge of the older adult (or an administrator; <c>403</c> otherwise). The
    ///     recipient must be the caregiver in charge or a family member with an active access (<c>400</c>). A new
    ///     notification is <c>Sent</c> and <c>createdAt</c> is set by the server.
    /// </remarks>
    /// <param name="resource">The notification data.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created notification, with its location.</returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(NotificationResource), StatusCodes.Status201Created,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> CreateNotification([FromBody] CreateNotificationResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = CreateNotificationCommandFromResourceAssembler.ToCommandFromResource(requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => CreatedAtAction(nameof(GetNotificationById), new { id = record.Id },
                NotificationResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromPlanningErrorAssembler.ToActionResult(error, this, localizer));
    }

    /// <summary>
    ///     Marks a notification as read.
    /// </summary>
    /// <remarks>
    ///     Only the recipient (or an administrator). Send <c>status: Read</c>; <c>readAt</c> is set by the server.
    ///     Sending the current status changes nothing; any other change is <c>409</c>. The other fields of the body
    ///     are ignored because the content never changes.
    /// </remarks>
    /// <param name="id">Notification identifier.</param>
    /// <param name="resource">The status (the whole notification can be sent).</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated notification.</returns>
    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(NotificationResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> UpdateNotification(int id, [FromBody] UpdateNotificationResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = UpdateNotificationStatusCommandFromResourceAssembler.ToCommandFromResource(id, requester,
            resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(NotificationResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromPlanningErrorAssembler.ToActionResult(error, this, localizer));
    }
}
