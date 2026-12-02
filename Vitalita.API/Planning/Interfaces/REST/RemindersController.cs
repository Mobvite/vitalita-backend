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
///     Reminders of the older adults: personal reminders and the automatic ones of appointments and exams (US25, US34).
/// </summary>
/// <remarks>
///     Reads: the caregiver in charge, family members with an active access, and administrators. Writes: the
///     caregiver in charge and administrators. An older adult the requester cannot access (or that does not exist)
///     is <c>403</c>, never <c>404</c>. There is no <c>DELETE</c>: a reminder is reviewed or cancelled with <c>PUT</c>.
///     The automatic reminders are created by the client (policy of US25), so the API never duplicates them.
/// </remarks>
/// <param name="commandService">The reminder command service.</param>
/// <param name="queryService">The reminder query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Tags("Reminders")]
public class RemindersController(
    IReminderCommandService commandService,
    IReminderQueryService queryService,
    IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    private const string NotFoundKey = "ReminderNotFound";
    private const string ForbiddenKey = "PlanningAccessForbidden";

    /// <summary>
    ///     Lists the reminders of an older adult, or every reminder (administrators only).
    /// </summary>
    /// <remarks>
    ///     <para><c>?olderAdultId=</c>: the reminders of that older adult (<c>403</c> when the requester cannot read it).</para>
    ///     <para>Without <c>olderAdultId</c>: every reminder, administrators only.</para>
    ///     <para><c>status</c> and <c>type</c> filter the results in both cases. Sorted by <c>scheduledAt</c>.</para>
    /// </remarks>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="status">Optional filter: <c>Pending</c>, <c>Sent</c>, <c>Reviewed</c> or <c>Cancelled</c>.</param>
    /// <param name="type">Optional filter: <c>Appointment</c>, <c>Medication</c>, <c>Therapy</c>, <c>ExamResult</c> or <c>Other</c>.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The matching reminders (a plain array; empty when there are none).</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ReminderResource>), StatusCodes.Status200OK,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetReminders([FromQuery] int? olderAdultId, [FromQuery] ReminderStatus? status,
        [FromQuery] ReminderType? type, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = olderAdultId is { } value
            ? await queryService.Handle(new GetRemindersByOlderAdultIdQuery(requester, value, status, type),
                cancellationToken)
            : await queryService.Handle(new GetAllRemindersQuery(requester, status, type), cancellationToken);
        return result.Fold<ActionResult>(
            records => Ok(records.Select(ReminderResourceFromEntityAssembler.ToResourceFromEntity)),
            error => ActionResultFromPlanningErrorAssembler.ToActionResult(error, NotFoundKey, ForbiddenKey, this,
                localizer));
    }

    /// <summary>
    ///     Gets a reminder by identifier.
    /// </summary>
    /// <remarks><c>404</c> when it does not exist; <c>403</c> when the requester cannot read its older adult.</remarks>
    /// <param name="id">Reminder identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The reminder.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReminderResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetReminderById(int id, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetReminderByIdQuery(requester, id), cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(ReminderResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromPlanningErrorAssembler.ToActionResult(error, NotFoundKey, ForbiddenKey, this,
                localizer));
    }

    /// <summary>
    ///     Creates a reminder.
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge (or an administrator). <c>userId</c> is the token user. <c>scheduledAt</c>
    ///     cannot be in the past (5 minutes of tolerance; <c>400</c>) and <c>status</c> must be <c>Pending</c> or
    ///     <c>Sent</c>.
    /// </remarks>
    /// <param name="resource">The reminder data.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created reminder, with its location.</returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ReminderResource), StatusCodes.Status201Created, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> CreateReminder([FromBody] SaveReminderResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = CreateReminderCommandFromResourceAssembler.ToCommandFromResource(requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => CreatedAtAction(nameof(GetReminderById), new { id = record.Id },
                ReminderResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromPlanningErrorAssembler.ToActionResult(error, this, localizer));
    }

    /// <summary>
    ///     Replaces a reminder (also to review, cancel or reschedule it).
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge (or an administrator). Send <c>status: Reviewed</c> to mark it as reviewed
    ///     (<c>reviewedAt</c> is set by the server) or <c>Cancelled</c> to cancel it; both are final (<c>409</c>).
    ///     <c>scheduledAt</c> is compared as an instant with 1 second of tolerance and is checked against the past
    ///     only when it changes, so an overdue reminder can still be reviewed or cancelled. <c>olderAdultId</c>
    ///     cannot change (<c>409</c>).
    /// </remarks>
    /// <param name="id">Reminder identifier.</param>
    /// <param name="resource">The whole reminder.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated reminder.</returns>
    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ReminderResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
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
    public async Task<ActionResult> UpdateReminder(int id, [FromBody] SaveReminderResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = UpdateReminderCommandFromResourceAssembler.ToCommandFromResource(id, requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(ReminderResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromPlanningErrorAssembler.ToActionResult(error, this, localizer));
    }
}
