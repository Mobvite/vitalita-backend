using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.Monitoring.Application.Services;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Monitoring.Domain.Model.Queries;
using Vitalita.API.Monitoring.Interfaces.REST.Resources;
using Vitalita.API.Monitoring.Interfaces.REST.Transform;
using Vitalita.API.Resources;
using Vitalita.API.Shared.Infrastructure.Interfaces.ASP.Security;

namespace Vitalita.API.Monitoring.Interfaces.REST;

/// <summary>
///     Care activities, therapies and patient notes of the older adults (US20).
/// </summary>
/// <remarks>
///     Reads: the caregiver in charge, family members with an active access, and administrators. Writes: the
///     caregiver in charge and administrators. An older adult the requester cannot access (or that does not exist)
///     is <c>403</c>, never <c>404</c>. There is no <c>DELETE</c>: changes of state are sent with <c>PUT</c>.
/// </remarks>
/// <param name="commandService">The care activity command service.</param>
/// <param name="queryService">The care activity query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Tags("Care Activities")]
public class CareActivitiesController(
    ICareActivityCommandService commandService,
    ICareActivityQueryService queryService,
    IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    private const string NotFoundKey = "CareActivityNotFound";

    /// <summary>
    ///     Lists the care activities of an older adult, or every care activity (administrators only).
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         <c>?olderAdultId=</c>: the care activities of that older adult (<c>403</c> when the requester cannot read it).
    ///     </para>
    ///     <para>Without <c>olderAdultId</c>: every care activity, administrators only.</para>
    ///     <para><c>activityType</c> filters by category in both cases.</para>
    /// </remarks>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="activityType">Optional filter: <c>Observation</c>, <c>Medication</c>, <c>Feeding</c>, <c>Symptom</c> or <c>Therapy</c>.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The matching care activities (a plain array; empty when there are none).</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CareActivityResource>), StatusCodes.Status200OK,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetCareActivities([FromQuery] int? olderAdultId,
        [FromQuery] CareActivityType? activityType,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = olderAdultId is { } value
            ? await queryService.Handle(new GetCareActivitiesByOlderAdultIdQuery(requester, value, activityType),
                cancellationToken)
            : await queryService.Handle(new GetAllCareActivitiesQuery(requester, activityType), cancellationToken);
        return result.Fold<ActionResult>(
            records => Ok(records.Select(CareActivityResourceFromEntityAssembler.ToResourceFromEntity)),
            error => ActionResultFromMonitoringErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Gets a care activity by identifier.
    /// </summary>
    /// <remarks><c>404</c> when it does not exist; <c>403</c> when the requester cannot read its older adult.</remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The care activity.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CareActivityResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetCareActivityById(int id, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetCareActivityByIdQuery(requester, id), cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(CareActivityResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromMonitoringErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Records a care activity.
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge (or an administrator). <c>recordedByUserId</c> is the token user;
    ///     <c>performedAt</c> cannot be in the future. <c>completed</c> defaults to <c>true</c>.
    /// </remarks>
    /// <param name="resource">The care activity data.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created care activity, with its location.</returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(CareActivityResource), StatusCodes.Status201Created, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> CreateCareActivity([FromBody] SaveCareActivityResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = CreateCareActivityCommandFromResourceAssembler.ToCommandFromResource(requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => CreatedAtAction(nameof(GetCareActivityById), new { id = record.Id },
                CareActivityResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromMonitoringErrorAssembler.ToActionResult(error, this, localizer));
    }

    /// <summary>
    ///     Replaces a care activity.
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge (or an administrator). <c>olderAdultId</c> cannot change
    ///     (<c>409</c>); the original author is kept.
    /// </remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="resource">The whole care activity.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated care activity.</returns>
    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(CareActivityResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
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
    public async Task<ActionResult> UpdateCareActivity(int id, [FromBody] SaveCareActivityResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = UpdateCareActivityCommandFromResourceAssembler.ToCommandFromResource(id, requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(CareActivityResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromMonitoringErrorAssembler.ToActionResult(error, this, localizer));
    }
}
