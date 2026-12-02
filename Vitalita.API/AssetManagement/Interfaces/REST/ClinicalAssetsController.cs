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
///     Stored files of the older adults: exam photos and clinical documents (US19, TS06).
/// </summary>
/// <remarks>
///     The browser uploads the file to Cloudinary and sends only its metadata: the API stores the
///     <c>https://res.cloudinary.com</c> URL, never the file. Reads: the caregiver in charge, family members with an
///     active access, and administrators. Writes: the caregiver in charge and administrators. An older adult the
///     requester cannot access (or that does not exist) is <c>403</c>. There is no <c>DELETE</c>.
/// </remarks>
/// <param name="commandService">The clinical asset command service.</param>
/// <param name="queryService">The clinical asset query service.</param>
/// <param name="localizer">String localizer for response messages.</param>
[ApiController]
[Authorize]
[Route("api/v1/[controller]")]
[Tags("Clinical assets")]
public class ClinicalAssetsController(
    IClinicalAssetCommandService commandService,
    IClinicalAssetQueryService queryService,
    IStringLocalizer<SharedResource> localizer)
    : ControllerBase
{
    private const string NotFoundKey = "ClinicalAssetNotFound";

    /// <summary>
    ///     Lists the files of an older adult (<c>?olderAdultId=</c>), or every file (administrators only).
    /// </summary>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="assetType">Optional filter: <c>ExamImage</c>, <c>ClinicalDocument</c> or <c>EmergencyReport</c>.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The matching records (a plain array; empty when there are none).</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ClinicalAssetResource>), StatusCodes.Status200OK,
        MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetClinicalAssets([FromQuery] int? olderAdultId, [FromQuery] AssetType? assetType,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = olderAdultId is { } value
            ? await queryService.Handle(new GetClinicalAssetsByOlderAdultIdQuery(requester, value, assetType),
                cancellationToken)
            : await queryService.Handle(new GetAllClinicalAssetsQuery(requester, assetType), cancellationToken);
        return result.Fold<ActionResult>(
            records => Ok(records.Select(ClinicalAssetResourceFromEntityAssembler.ToResourceFromEntity)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Gets a clinical asset by identifier.
    /// </summary>
    /// <remarks><c>404</c> when it does not exist; <c>403</c> when the requester cannot read its older adult.</remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The clinical asset.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClinicalAssetResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> GetClinicalAssetById(int id, CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var result = await queryService.Handle(new GetClinicalAssetByIdQuery(requester, id), cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(ClinicalAssetResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, NotFoundKey, this, localizer));
    }

    /// <summary>
    ///     Registers a stored file (its metadata).
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge (or an administrator). <c>storageUrl</c> must be the <c>secure_url</c> of
    ///     Cloudinary (<c>https://res.cloudinary.com/...</c>; <c>400</c> otherwise) and <c>contentType</c> one of
    ///     <c>image/jpeg</c>, <c>image/png</c>, <c>image/webp</c> or <c>application/pdf</c> (<c>415</c> otherwise).
    ///     <c>uploadedAt</c> is set by the server.
    /// </remarks>
    /// <param name="resource">The clinical asset data.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created clinical asset, with its location.</returns>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ClinicalAssetResource), StatusCodes.Status201Created, MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> CreateClinicalAsset([FromBody] SaveClinicalAssetResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = CreateClinicalAssetCommandFromResourceAssembler.ToCommandFromResource(requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => CreatedAtAction(nameof(GetClinicalAssetById), new { id = record.Id },
                ClinicalAssetResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, this, localizer));
    }

    /// <summary>
    ///     Replaces the metadata of a stored file.
    /// </summary>
    /// <remarks>
    ///     Only the caregiver in charge (or an administrator). Same rules as the creation; <c>olderAdultId</c>
    ///     cannot change (<c>409</c>).
    /// </remarks>
    /// <param name="id">Record identifier.</param>
    /// <param name="resource">The whole clinical asset.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated clinical asset.</returns>
    [HttpPut("{id:int}")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(typeof(ClinicalAssetResource), StatusCodes.Status200OK, MediaTypeNames.Application.Json)]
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
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult> UpdateClinicalAsset(int id, [FromBody] SaveClinicalAssetResource resource,
        CancellationToken cancellationToken)
    {
        if (User.ToRequester() is not { } requester) return Challenge();

        var command = UpdateClinicalAssetCommandFromResourceAssembler.ToCommandFromResource(id, requester, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return result.Fold<ActionResult>(
            record => Ok(ClinicalAssetResourceFromEntityAssembler.ToResourceFromEntity(record)),
            error => ActionResultFromAssetManagementErrorAssembler.ToActionResult(error, this, localizer));
    }
}
