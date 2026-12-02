using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using Vitalita.API.Planning.Interfaces.REST.Resources;
using Vitalita.API.Resources;

namespace Vitalita.API.Planning.Interfaces.REST.Transform;

/// <summary>
///     Assembles localized OpenAPI metadata (summaries, descriptions, response texts and examples)
///     for the Planning REST endpoints and resources.
/// </summary>
public static class LocalizedOpenApiAssembler
{
    private static readonly IReadOnlySet<string> Controllers = new HashSet<string> { "Reminders", "Notifications" };

    private static readonly IReadOnlyDictionary<string, string> ListResponses = new Dictionary<string, string>
    {
        ["200"] = "PlanningListResponse",
        ["400"] = "PlanningValidationErrorResponse",
        ["401"] = "PlanningUnauthorizedResponse",
        ["403"] = "PlanningForbiddenResponse"
    };

    private static readonly IReadOnlyDictionary<string, string> ItemResponses = new Dictionary<string, string>
    {
        ["200"] = "PlanningItemResponse",
        ["401"] = "PlanningUnauthorizedResponse",
        ["403"] = "PlanningForbiddenResponse",
        ["404"] = "PlanningNotFoundResponse"
    };

    private static readonly IReadOnlyDictionary<string, string> CreateResponses = new Dictionary<string, string>
    {
        ["201"] = "PlanningCreatedResponse",
        ["400"] = "PlanningValidationErrorResponse",
        ["401"] = "PlanningUnauthorizedResponse",
        ["403"] = "PlanningForbiddenResponse",
        ["500"] = "PlanningServerErrorResponse"
    };

    private static readonly IReadOnlyDictionary<string, string> UpdateResponses = new Dictionary<string, string>
    {
        ["200"] = "PlanningUpdatedResponse",
        ["400"] = "PlanningValidationErrorResponse",
        ["401"] = "PlanningUnauthorizedResponse",
        ["403"] = "PlanningForbiddenResponse",
        ["404"] = "PlanningNotFoundResponse",
        ["409"] = "PlanningConflictResponse",
        ["500"] = "PlanningServerErrorResponse"
    };

    private static readonly Dictionary<string, IReadOnlyDictionary<string, string>> OperationResponses = new()
    {
        ["GetReminders"] = ListResponses,
        ["GetReminderById"] = ItemResponses,
        ["CreateReminder"] = CreateResponses,
        ["UpdateReminder"] = UpdateResponses,
        ["GetNotifications"] = ListResponses,
        ["GetNotificationById"] = ItemResponses,
        ["CreateNotification"] = CreateResponses,
        ["UpdateNotification"] = UpdateResponses
    };

    private static readonly Dictionary<Type, string> SchemaResources = new()
    {
        [typeof(ReminderResource)] = "PlanningReminderResourceSchema",
        [typeof(SaveReminderResource)] = "PlanningSaveReminderResourceSchema",
        [typeof(NotificationResource)] = "PlanningNotificationResourceSchema",
        [typeof(CreateNotificationResource)] = "PlanningCreateNotificationResourceSchema",
        [typeof(UpdateNotificationResource)] = "PlanningUpdateNotificationResourceSchema"
    };

    private static readonly Dictionary<string, (string Description, JsonNode? Example)> PropertyResources = new()
    {
        ["id"] = ("PlanningIdProperty", JsonValue.Create(1)),
        ["olderAdultId"] = ("PlanningOlderAdultIdProperty", JsonValue.Create(1)),
        ["userId"] = ("PlanningUserIdProperty", JsonValue.Create(1)),
        ["relatedRecordId"] = ("PlanningRelatedRecordIdProperty", JsonValue.Create(3)),
        ["scheduledAt"] = ("PlanningScheduledAtProperty", JsonValue.Create("2026-12-18T15:30:00Z")),
        ["reviewedAt"] = ("PlanningReviewedAtProperty", JsonValue.Create("2026-12-18T16:00:00Z")),
        ["recipientUserId"] = ("PlanningRecipientUserIdProperty", JsonValue.Create(2)),
        ["title"] = ("PlanningTitleProperty", JsonValue.Create("Nuevo examen")),
        ["createdAt"] = ("PlanningCreatedAtProperty", JsonValue.Create("2026-11-11T15:00:00Z")),
        ["readAt"] = ("PlanningReadAtProperty", JsonValue.Create("2026-11-11T16:00:00Z"))
    };

    private static readonly Dictionary<(Type Type, string Property), (string Description, JsonNode? Example)>
        TypePropertyResources = new()
        {
            [(typeof(ReminderResource), "type")] = ("PlanningReminderTypeProperty", JsonValue.Create("Appointment")),
            [(typeof(SaveReminderResource), "type")] = ("PlanningReminderTypeProperty",
                JsonValue.Create("Appointment")),
            [(typeof(ReminderResource), "status")] = ("PlanningReminderStatusProperty", JsonValue.Create("Pending")),
            [(typeof(SaveReminderResource), "status")] = ("PlanningReminderStatusProperty",
                JsonValue.Create("Pending")),
            [(typeof(ReminderResource), "message")] =
                ("PlanningReminderMessageProperty", JsonValue.Create("Cita de Cardiología mañana a las 10:30.")),
            [(typeof(SaveReminderResource), "message")] =
                ("PlanningReminderMessageProperty", JsonValue.Create("Cita de Cardiología mañana a las 10:30.")),
            [(typeof(NotificationResource), "type")] =
                ("PlanningNotificationTypeProperty", JsonValue.Create("ExamUpdate")),
            [(typeof(CreateNotificationResource), "type")] =
                ("PlanningNotificationTypeProperty", JsonValue.Create("ExamUpdate")),
            [(typeof(NotificationResource), "status")] =
                ("PlanningNotificationStatusProperty", JsonValue.Create("Sent")),
            [(typeof(UpdateNotificationResource), "status")] =
                ("PlanningNotificationStatusProperty", JsonValue.Create("Read")),
            [(typeof(NotificationResource), "message")] =
                ("PlanningNotificationMessageProperty", JsonValue.Create("Se registró el examen Perfil lipídico.")),
            [(typeof(CreateNotificationResource), "message")] =
                ("PlanningNotificationMessageProperty", JsonValue.Create("Se registró el examen Perfil lipídico."))
        };

    /// <summary>
    ///     Localizes the summary, description, operation id and response descriptions of the Planning operations.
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
        operation.Summary = localizer[$"Planning{action.ActionName}Summary"].Value;
        operation.Description = localizer[$"Planning{action.ActionName}Description"].Value;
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
    ///     Localizes the description of the Planning resource schemas and adds examples to their properties.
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
        if (declaringType is null || !SchemaResources.ContainsKey(declaringType)) return Task.CompletedTask;
        var name = context.JsonPropertyInfo!.Name;
        if (!TypePropertyResources.TryGetValue((declaringType, name), out var property) &&
            !PropertyResources.TryGetValue(name, out property))
            return Task.CompletedTask;

        schema.Description = localizer[property.Description].Value;
        if (property.Example is not null) schema.Example = property.Example.DeepClone();
        return Task.CompletedTask;
    }
}
