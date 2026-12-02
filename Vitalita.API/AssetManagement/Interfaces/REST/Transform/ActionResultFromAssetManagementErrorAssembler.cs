using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.Resources;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts the Asset Management application errors into RFC 7807 responses with localized titles.
/// </summary>
/// <remarks>
///     A MIME type that is not accepted is <c>415 Unsupported Media Type</c> (TS06). Business rule violations on a
///     field (storage URL, file of another older adult) are <c>400</c> validation problems on that field.
/// </remarks>
public static class ActionResultFromAssetManagementErrorAssembler
{
    /// <summary>
    ///     Converts a query error into <c>403</c> or <c>404</c>.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="notFoundKey">The <c>.resx</c> key of the not found title of the resource.</param>
    /// <param name="controller">The controller that handles the request.</param>
    /// <param name="localizer">The localizer.</param>
    /// <returns>The problem response.</returns>
    public static ActionResult ToActionResult(AssetManagementQueryError error, string notFoundKey,
        ControllerBase controller, IStringLocalizer<SharedResource> localizer) =>
        error switch
        {
            AssetManagementQueryError.NotFound =>
                Problem(controller, StatusCodes.Status404NotFound, localizer[notFoundKey]),
            _ => Forbidden(controller, localizer)
        };

    /// <summary>
    ///     Converts a clinical asset command error into <c>400</c>, <c>403</c>, <c>404</c>, <c>409</c>, <c>415</c> or
    ///     <c>500</c>.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="controller">The controller that handles the request.</param>
    /// <param name="localizer">The localizer.</param>
    /// <returns>The problem response.</returns>
    public static ActionResult ToActionResult(ClinicalAssetCommandError error, ControllerBase controller,
        IStringLocalizer<SharedResource> localizer) =>
        error switch
        {
            ClinicalAssetCommandError.NotFound =>
                Problem(controller, StatusCodes.Status404NotFound, localizer["ClinicalAssetNotFound"]),
            ClinicalAssetCommandError.Forbidden => Forbidden(controller, localizer),
            ClinicalAssetCommandError.OlderAdultNotFound => OlderAdultNotFound(controller, localizer),
            ClinicalAssetCommandError.OlderAdultChangeNotAllowed => OlderAdultChange(controller, localizer),
            ClinicalAssetCommandError.InvalidStorageUrl =>
                FieldProblem(controller, "storageUrl", localizer["InvalidCloudinaryUrl"]),
            ClinicalAssetCommandError.UnsupportedContentType =>
                Problem(controller, StatusCodes.Status415UnsupportedMediaType, localizer["UnsupportedFileType"]),
            _ => ServerError(controller, localizer)
        };

    /// <summary>
    ///     Converts an evidence command error into <c>400</c>, <c>403</c>, <c>404</c>, <c>409</c> or <c>500</c>.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="controller">The controller that handles the request.</param>
    /// <param name="localizer">The localizer.</param>
    /// <returns>The problem response.</returns>
    public static ActionResult ToActionResult(ExamEvidenceCommandError error, ControllerBase controller,
        IStringLocalizer<SharedResource> localizer) =>
        error switch
        {
            ExamEvidenceCommandError.NotFound =>
                Problem(controller, StatusCodes.Status404NotFound, localizer["ExamEvidenceNotFound"]),
            ExamEvidenceCommandError.Forbidden => Forbidden(controller, localizer),
            ExamEvidenceCommandError.ExamNotFound =>
                FieldProblem(controller, "examId", localizer["EvidenceExamNotFound"]),
            ExamEvidenceCommandError.AssetNotFound =>
                FieldProblem(controller, "assetId", localizer["EvidenceAssetNotFound"]),
            ExamEvidenceCommandError.LinkChangeNotAllowed =>
                Problem(controller, StatusCodes.Status409Conflict, localizer["EvidenceLinkChangeNotAllowed"]),
            ExamEvidenceCommandError.DuplicateEvidence =>
                Problem(controller, StatusCodes.Status409Conflict, localizer["DuplicateEvidence"]),
            _ => ServerError(controller, localizer)
        };

    /// <summary>
    ///     Converts an emergency report command error into <c>400</c>, <c>403</c>, <c>404</c>, <c>409</c> or
    ///     <c>500</c>.
    /// </summary>
    /// <param name="error">The error.</param>
    /// <param name="controller">The controller that handles the request.</param>
    /// <param name="localizer">The localizer.</param>
    /// <returns>The problem response.</returns>
    public static ActionResult ToActionResult(EmergencyReportCommandError error, ControllerBase controller,
        IStringLocalizer<SharedResource> localizer) =>
        error switch
        {
            EmergencyReportCommandError.NotFound =>
                Problem(controller, StatusCodes.Status404NotFound, localizer["EmergencyReportNotFound"]),
            EmergencyReportCommandError.Forbidden => Forbidden(controller, localizer),
            EmergencyReportCommandError.OlderAdultNotFound => OlderAdultNotFound(controller, localizer),
            EmergencyReportCommandError.OlderAdultChangeNotAllowed => OlderAdultChange(controller, localizer),
            EmergencyReportCommandError.InvalidFileUrl =>
                FieldProblem(controller, "fileUrl", localizer["InvalidCloudinaryUrl"]),
            EmergencyReportCommandError.StatusTransitionNotAllowed =>
                Problem(controller, StatusCodes.Status409Conflict,
                    localizer["EmergencyReportStatusTransitionNotAllowed"]),
            _ => ServerError(controller, localizer)
        };

    private static ObjectResult Forbidden(ControllerBase controller, IStringLocalizer<SharedResource> localizer) =>
        Problem(controller, StatusCodes.Status403Forbidden, localizer["AssetAccessForbidden"]);

    private static ObjectResult OlderAdultNotFound(ControllerBase controller,
        IStringLocalizer<SharedResource> localizer) =>
        Problem(controller, StatusCodes.Status400BadRequest, localizer["OlderAdultDoesNotExist"]);

    private static ObjectResult OlderAdultChange(ControllerBase controller,
        IStringLocalizer<SharedResource> localizer) =>
        Problem(controller, StatusCodes.Status409Conflict, localizer["AssetOlderAdultChangeNotAllowed"]);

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
