using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.AssetManagement.Application.Services;
using Vitalita.API.AssetManagement.Domain.Model.Queries;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;
using Vitalita.API.AssetManagement.Interfaces.REST.Transform;
using Vitalita.API.Resources;
using Vitalita.API.Shared.Infrastructure.Interfaces.ASP.Security;

namespace Vitalita.API.AssetManagement.Interfaces.REST;

/// <summary>
///     Records of the generated emergency summaries (US26, US37).
/// </summary>
/// <remarks>
///     The PDF is built in the browser; the API records who generated it, when and its state. Reads: the caregiver
///     in charge, family members with an active access, and administrators. Both the caregiver in charge and
///     family members with an active access record the reports they generate; only the author (or an
///     administrator) updates one. There is no <c>DELETE</c>.
/// </remarks>
/// <param name="commandService">The emergency report command service.</param>
/// <param name="queryService">The emergency report query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Tags("Emergency reports")]
public class EmergencyReportsController(
    IEmergencyReportCommandService commandService,
    IEmergencyReportQueryService queryService,
    IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    private const string NotFoundKey = "EmergencyReportNotFound";

    /// <summary>
    ///     Lists the emergency reports of an older adult (<c>?olderAdultId=</c>, newest first), or every report
    ///     (administrators only).
    /// </summary>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="status">Optional filter: <c>Pending</c>, <c>Generated</c> or <c>Failed</c>.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The matching records (a plain array; empty when there are none).</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EmergencyReportResource>), StatusCodes.Status200OK,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetEmergencyReports([FromQuery] int? olderAdultId,
        [FromQuery] EmergencyReportStatus? status, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = olderAdultId is { } value
            ? await queryService.Handle(new GetEmergencyReportsByOlderAdultIdQuery(requester, value, status),
                cancellationToken)
            : await queryService.Handle(new GetAllEmergencyReportsQuery(requester, status), cancellationToken);
        return result.Fold<ActionResult>(
            records => Ok(records.Select(EmergencyReportResourceFromEntityAssembler.ToResourceFromEntity)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Gets a emergency report by identifier.
    /// </summary>
    /// <remarks><c>404</c> when it does not exist; <c>403</c> when the requester cannot read its older adult.</remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The emergency report.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmergencyReportResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetEmergencyReportById(int id, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetEmergencyReportByIdQuery(requester, id), cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(EmergencyReportResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Records an emergency report.
    /// </summary>
    /// <remarks>
    ///     The caregiver in charge or a family member with an active access (or an administrator).
    ///     <c>generatedByUserId</c> and <c>generatedAt</c> are set by the server. Any <c>status</c> is accepted
    ///     (the browser builds the PDF first) and an empty or <c>null</c> <c>fileUrl</c> means no stored file.
    /// </remarks>
    /// <param name="resource">The emergency report data.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created emergency report, with its location.</returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(EmergencyReportResource), StatusCodes.Status201Created,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> CreateEmergencyReport([FromBody] SaveEmergencyReportResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = CreateEmergencyReportCommandFromResourceAssembler.ToCommandFromResource(requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => CreatedAtAction(nameof(GetEmergencyReportById), new { id = record.Id },
                EmergencyReportResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, this, localizer));
    }

    /// <summary>
    ///     Updates the state and the file of an emergency report.
    /// </summary>
    /// <remarks>
    ///     Only the author (or an administrator). <c>Generated</c> and <c>Failed</c> are final (<c>409</c>);
    ///     <c>olderAdultId</c> cannot change (<c>409</c>).
    /// </remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="resource">The whole emergency report.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated emergency report.</returns>
    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(EmergencyReportResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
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
    public async Task<ActionResult> UpdateEmergencyReport(int id, [FromBody] SaveEmergencyReportResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = UpdateEmergencyReportCommandFromResourceAssembler.ToCommandFromResource(id, requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(EmergencyReportResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, this, localizer));
    }
}
