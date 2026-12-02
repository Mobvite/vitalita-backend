using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;
using Vitalita.API.Resources;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Assembles localized OpenAPI metadata (summaries, descriptions, response texts and examples)
///     for the Asset Management REST endpoints and resources.
/// </summary>
public static class LocalizedOpenApiAssembler
{
    private static readonly IReadOnlySet<string> Controllers =
        new HashSet<string> { "ClinicalAssets", "ExamEvidences", "EmergencyReports" };

    private static readonly IReadOnlyDictionary<string, string> ListResponses = new Dictionary<string, string>
    {
        ["200"] = "AssetsListResponse",
        ["400"] = "AssetsValidationErrorResponse",
        ["401"] = "AssetsUnauthorizedResponse",
        ["403"] = "AssetsForbiddenResponse"
    };

    private static readonly IReadOnlyDictionary<string, string> ItemResponses = new Dictionary<string, string>
    {
        ["200"] = "AssetsItemResponse",
        ["401"] = "AssetsUnauthorizedResponse",
        ["403"] = "AssetsForbiddenResponse",
        ["404"] = "AssetsNotFoundResponse"
    };

    private static readonly IReadOnlyDictionary<string, string> CreateResponses = new Dictionary<string, string>
    {
        ["201"] = "AssetsCreatedResponse",
        ["400"] = "AssetsValidationErrorResponse",
        ["401"] = "AssetsUnauthorizedResponse",
        ["403"] = "AssetsForbiddenResponse",
        ["409"] = "AssetsConflictResponse",
        ["415"] = "AssetsUnsupportedMediaTypeResponse",
        ["500"] = "AssetsServerErrorResponse"
    };

    private static readonly IReadOnlyDictionary<string, string> UpdateResponses = new Dictionary<string, string>
    {
        ["200"] = "AssetsUpdatedResponse",
        ["400"] = "AssetsValidationErrorResponse",
        ["401"] = "AssetsUnauthorizedResponse",
        ["403"] = "AssetsForbiddenResponse",
        ["404"] = "AssetsNotFoundResponse",
        ["409"] = "AssetsConflictResponse",
        ["415"] = "AssetsUnsupportedMediaTypeResponse",
        ["500"] = "AssetsServerErrorResponse"
    };

    private static readonly Dictionary<string, IReadOnlyDictionary<string, string>> OperationResponses = new()
    {
        ["GetClinicalAssets"] = ListResponses,
        ["GetClinicalAssetById"] = ItemResponses,
        ["CreateClinicalAsset"] = CreateResponses,
        ["UpdateClinicalAsset"] = UpdateResponses,
        ["GetExamEvidences"] = ListResponses,
        ["GetExamEvidenceById"] = ItemResponses,
        ["CreateExamEvidence"] = CreateResponses,
        ["UpdateExamEvidence"] = UpdateResponses,
        ["GetEmergencyReports"] = ListResponses,
        ["GetEmergencyReportById"] = ItemResponses,
        ["CreateEmergencyReport"] = CreateResponses,
        ["UpdateEmergencyReport"] = UpdateResponses
    };

    private static readonly Dictionary<Type, string> SchemaResources = new()
    {
        [typeof(ClinicalAssetResource)] = "AssetsClinicalAssetResourceSchema",
        [typeof(SaveClinicalAssetResource)] = "AssetsSaveClinicalAssetResourceSchema",
        [typeof(ExamEvidenceResource)] = "AssetsExamEvidenceResourceSchema",
        [typeof(SaveExamEvidenceResource)] = "AssetsSaveExamEvidenceResourceSchema",
        [typeof(EmergencyReportResource)] = "AssetsEmergencyReportResourceSchema",
        [typeof(SaveEmergencyReportResource)] = "AssetsSaveEmergencyReportResourceSchema"
    };

    private static readonly Dictionary<string, (string Description, JsonNode? Example)> PropertyResources = new()
    {
        ["id"] = ("AssetsIdProperty", JsonValue.Create(1)),
        ["olderAdultId"] = ("AssetsOlderAdultIdProperty", JsonValue.Create(1)),
        ["fileName"] = ("AssetsFileNameProperty", JsonValue.Create("hemograma-completo.jpg")),
        ["storageUrl"] = ("AssetsStorageUrlProperty",
            JsonValue.Create("https://res.cloudinary.com/demo/image/upload/v1/vitalita/evidences/hemograma.jpg")),
        ["contentType"] = ("AssetsContentTypeProperty", JsonValue.Create("image/jpeg")),
        ["assetType"] = ("AssetsAssetTypeProperty", JsonValue.Create("ExamImage")),
        ["uploadedAt"] = ("AssetsUploadedAtProperty", JsonValue.Create("2026-11-11T15:00:00Z")),
        ["uploadedByUserId"] = ("AssetsUploadedByUserIdProperty", JsonValue.Create(1)),
        ["examId"] = ("AssetsExamIdProperty", JsonValue.Create(1)),
        ["assetId"] = ("AssetsAssetIdProperty", JsonValue.Create(1)),
        ["description"] = ("AssetsDescriptionProperty", JsonValue.Create("Resultado entregado por el laboratorio.")),
        ["generatedByUserId"] = ("AssetsGeneratedByUserIdProperty", JsonValue.Create(1)),
        ["generatedAt"] = ("AssetsGeneratedAtProperty", JsonValue.Create("2026-11-11T15:00:00Z")),
        ["fileUrl"] = ("AssetsFileUrlProperty", JsonValue.Create("")),
        ["status"] = ("AssetsStatusProperty", JsonValue.Create("Generated"))
    };

    /// <summary>
    ///     Localizes the summary, description, operation id and response descriptions of the Asset Management
    ///     operations.
    /// </summary>
    /// <param name="operation">The OpenAPI operation being transformed.</param>
    /// <param name="context">The transformer context, used to resolve the localizer and action descriptor.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A completed task.</returns>
    public static Task TransformOperationAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.Description.ActionDescriptor is not ControllerActionDescriptor action ||
            !Controllers.Contains(action.ControllerName) ||
            !OperationResponses.TryGetValue(action.ActionName, out var responses))
            return Task.CompletedTask;

        var localizer = context.ApplicationServices.GetRequiredService<IStringLocalizer<SharedResource>>();
        operation.OperationId = action.ActionName;
        operation.Summary = localizer[$"Assets{action.ActionName}Summary"].Value;
        operation.Description = localizer[$"Assets{action.ActionName}Description"].Value;
        if (operation.Responses is null) return Task.CompletedTask;

        foreach (var (statusCode, resourceKey) in responses)
        {
            if (operation.Responses.TryGetValue(statusCode, out var response) &&
                response is OpenApiResponse openApiResponse)
                openApiResponse.Description = localizer[resourceKey].Value;
        }

        return Task.CompletedTask;
    }

    /// <summary>
    ///     Localizes the description of the Asset Management resource schemas and adds examples to their properties.
    /// </summary>
    /// <param name="schema">The OpenAPI schema being transformed.</param>
    /// <param name="context">The transformer context, used to resolve the localizer and type information.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A completed task.</returns>
    public static Task TransformSchemaAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        var localizer = context.ApplicationServices.GetRequiredService<IStringLocalizer<SharedResource>>();
        if (SchemaResources.TryGetValue(context.JsonTypeInfo.Type, out var schemaKey))
            schema.Description = localizer[schemaKey].Value;

        var declaringType = context.JsonPropertyInfo?.DeclaringType;
        if (declaringType is null || !SchemaResources.ContainsKey(declaringType) ||
            !PropertyResources.TryGetValue(context.JsonPropertyInfo!.Name, out var property))
            return Task.CompletedTask;

        schema.Description = localizer[property.Description].Value;
        if (property.Example is not null) schema.Example = property.Example.DeepClone();
        return Task.CompletedTask;
    }
}
