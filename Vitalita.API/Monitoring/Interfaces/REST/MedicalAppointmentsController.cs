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
///     Medical appointments of the older adults and their results (US16, US17).
/// </summary>
/// <remarks>
///     Reads: the caregiver in charge, family members with an active access, and administrators. Writes: the
///     caregiver in charge and administrators. An older adult the requester cannot access (or that does not exist)
///     is <c>403</c>, never <c>404</c>. There is no <c>DELETE</c>: changes of state are sent with <c>PUT</c>.
/// </remarks>
/// <param name="commandService">The medical appointment command service.</param>
/// <param name="queryService">The medical appointment query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Tags("Medical Appointments")]
public class MedicalAppointmentsController(
    IMedicalAppointmentCommandService commandService,
    IMedicalAppointmentQueryService queryService,
    IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    private const string NotFoundKey = "MedicalAppointmentNotFound";

    /// <summary>
    ///     Lists the medical appointments of an older adult, or every medical appointment (administrators only).
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         <c>?olderAdultId=</c>: the medical appointments of that older adult (<c>403</c> when the requester cannot read it).
    ///     </para>
    ///     <para>Without <c>olderAdultId</c>: every medical appointment, administrators only.</para>
    ///     <para><c>status</c> filters by status in both cases.</para>
    /// </remarks>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="status">Optional filter: <c>Scheduled</c>, <c>Completed</c> or <c>Cancelled</c>.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The matching medical appointments (a plain array; empty when there are none).</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MedicalAppointmentResource>), StatusCodes.Status200OK,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetMedicalAppointments([FromQuery] int? olderAdultId,
        [FromQuery] AppointmentStatus? status,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = olderAdultId is { } value
            ? await queryService.Handle(new GetMedicalAppointmentsByOlderAdultIdQuery(requester, value, status),
                cancellationToken)
            : await queryService.Handle(new GetAllMedicalAppointmentsQuery(requester, status), cancellationToken);
        return result.Fold<ActionResult>(
            records => Ok(records.Select(MedicalAppointmentResourceFromEntityAssembler.ToResourceFromEntity)),
            error => ActionResultFromMonitoringErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Gets a medical appointment by identifier.
    /// </summary>
    /// <remarks><c>404</c> when it does not exist; <c>403</c> when the requester cannot read its older adult.</remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The medical appointment.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MedicalAppointmentResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetMedicalAppointmentById(int id, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetMedicalAppointmentByIdQuery(requester, id), cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(MedicalAppointmentResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromMonitoringErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Registers a medical appointment.
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge (or an administrator). <c>scheduledAt</c> is a UTC instant and can
    ///     be in the past or in the future.
    /// </remarks>
    /// <param name="resource">The medical appointment data.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created medical appointment, with its location.</returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(MedicalAppointmentResource), StatusCodes.Status201Created,
        MediaTypeNames.Application.Json)]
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
    public async Task<ActionResult> CreateMedicalAppointment([FromBody] SaveMedicalAppointmentResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = CreateMedicalAppointmentCommandFromResourceAssembler.ToCommandFromResource(requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => CreatedAtAction(nameof(GetMedicalAppointmentById), new { id = record.Id },
                MedicalAppointmentResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromMonitoringErrorAssembler.ToActionResult(error, this, localizer));
    }

    /// <summary>
    ///     Replaces a medical appointment.
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge (or an administrator). Send <c>status: Completed</c> with
    ///     <c>result</c> and <c>observations</c> to register the outcome, or <c>Cancelled</c> to cancel it (there is
    ///     no delete). Completed and cancelled appointments keep their status (<c>409</c>); <c>olderAdultId</c> cannot
    ///     change (<c>409</c>).
    /// </remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="resource">The whole medical appointment.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated medical appointment.</returns>
    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(MedicalAppointmentResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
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
    public async Task<ActionResult> UpdateMedicalAppointment(int id, [FromBody] SaveMedicalAppointmentResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = UpdateMedicalAppointmentCommandFromResourceAssembler.ToCommandFromResource(id, requester,
            resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(MedicalAppointmentResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromMonitoringErrorAssembler.ToActionResult(error, this, localizer));
    }
}
