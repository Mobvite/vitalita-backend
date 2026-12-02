using System.Net.Mime;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.AssetManagement.Application.Services;
using Vitalita.API.AssetManagement.Domain.Model.Queries;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;
using Vitalita.API.AssetManagement.Interfaces.REST.Transform;
using Vitalita.API.Resources;
using Vitalita.API.Shared.Infrastructure.Interfaces.ASP.Security;

namespace Vitalita.API.AssetManagement.Interfaces.REST;

/// <summary>
///     Links between stored files and the medical exams they prove (US19, TS06).
/// </summary>
/// <remarks>
///     Access is decided by the older adult of the exam: reads need the caregiver in charge, a family member with
///     an active access or an administrator; writes need the caregiver in charge or an administrator. There is no
///     <c>DELETE</c>.
/// </remarks>
/// <param name="commandService">The exam evidence command service.</param>
/// <param name="queryService">The exam evidence query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Tags("Exam Evidences")]
public class ExamEvidencesController(
    IExamEvidenceCommandService commandService,
    IExamEvidenceQueryService queryService,
    IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    private const string NotFoundKey = "ExamEvidenceNotFound";

    /// <summary>
    ///     Lists the evidences of several exams (<c>?examId=1&amp;examId=2</c>), or every evidence
    ///     (administrators only). The evidences of exams the requester cannot read are left out.
    /// </summary>
    /// <param name="examId">Medical exam identifiers, repeated: <c>?examId=1&amp;examId=2</c>.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The matching records (a plain array; empty when there are none).</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ExamEvidenceResource>), StatusCodes.Status200OK,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetExamEvidences([FromQuery(Name = "examId")] int[]? examId,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = examId is { Length: > 0 }
            ? await queryService.Handle(new GetExamEvidencesByExamIdsQuery(requester, examId), cancellationToken)
            : await queryService.Handle(new GetAllExamEvidencesQuery(requester), cancellationToken);
        return result.Fold<ActionResult>(
            records => Ok(records.Select(ExamEvidenceResourceFromEntityAssembler.ToResourceFromEntity)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Gets a exam evidence by identifier.
    /// </summary>
    /// <remarks><c>404</c> when it does not exist; <c>403</c> when the requester cannot read its older adult.</remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The exam evidence.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExamEvidenceResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetExamEvidenceById(int id, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetExamEvidenceByIdQuery(requester, id), cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(ExamEvidenceResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Links a stored file to a medical exam.
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge of the older adult of the exam (or an administrator). The file must
    ///     belong to the same older adult (<c>400</c>) and can be linked to an exam once (<c>409</c>).
    /// </remarks>
    /// <param name="resource">The exam evidence data.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created exam evidence, with its location.</returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ExamEvidenceResource), StatusCodes.Status201Created, MediaTypeNames.Application.Json)]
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
    public async Task<ActionResult> CreateExamEvidence([FromBody] SaveExamEvidenceResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = CreateExamEvidenceCommandFromResourceAssembler.ToCommandFromResource(requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => CreatedAtAction(nameof(GetExamEvidenceById), new { id = record.Id },
                ExamEvidenceResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, this, localizer));
    }

    /// <summary>
    ///     Replaces the description of an evidence.
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge (or an administrator). Only <c>description</c> changes; <c>examId</c>
    ///     and <c>assetId</c> cannot change (<c>409</c>).
    /// </remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="resource">The whole exam evidence.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated exam evidence.</returns>
    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ExamEvidenceResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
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
    public async Task<ActionResult> UpdateExamEvidence(int id, [FromBody] SaveExamEvidenceResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = UpdateExamEvidenceCommandFromResourceAssembler.ToCommandFromResource(id, requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(ExamEvidenceResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, this, localizer));
    }
}
