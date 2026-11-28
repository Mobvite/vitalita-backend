using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Localization;
using Microsoft.OpenApi;
using Vitalita.API.Resources;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Transform;

/// <summary>
///     Assembles localized OpenAPI metadata (summaries, descriptions, response texts and examples)
///     for the Subscriptions REST endpoints and resources.
/// </summary>
public static class LocalizedOpenApiAssembler
{
    private static readonly IReadOnlySet<string> Controllers =
        new HashSet<string> { "Plans", "Subscriptions", "Payments" };

    private static readonly Dictionary<string, string> CommonResponses = new()
    {
        ["200"] = "SubscriptionsOkResponse",
        ["201"] = "SubscriptionsCreatedResponse",
        ["400"] = "SubscriptionsValidationErrorResponse",
        ["401"] = "SubscriptionsUnauthorizedResponse",
        ["402"] = "SubscriptionsPaymentRejectedResponse",
        ["403"] = "SubscriptionsForbiddenResponse",
        ["404"] = "SubscriptionsNotFoundResponse",
        ["409"] = "SubscriptionsConflictResponse",
        ["500"] = "SubscriptionsServerErrorResponse",
        ["502"] = "SubscriptionsGatewayUnavailableResponse"
    };

    private static readonly IReadOnlySet<string> Operations = new HashSet<string>
    {
        "GetPlans", "GetPlanById", "GetSubscriptions", "GetSubscriptionById", "CreateSubscription",
        "UpdateSubscription", "GetPayments", "GetPaymentById", "CreatePayment"
    };

    private static readonly Dictionary<Type, string> SchemaResources = new()
    {
        [typeof(PlanResource)] = "SubscriptionsPlanResourceSchema",
        [typeof(SubscriptionResource)] = "SubscriptionsSubscriptionResourceSchema",
        [typeof(CreateSubscriptionResource)] = "SubscriptionsCreateSubscriptionResourceSchema",
        [typeof(UpdateSubscriptionResource)] = "SubscriptionsUpdateSubscriptionResourceSchema",
        [typeof(PaymentResource)] = "SubscriptionsPaymentResourceSchema",
        [typeof(CreatePaymentResource)] = "SubscriptionsCreatePaymentResourceSchema"
    };

    private static readonly Dictionary<string, (string Description, JsonNode? Example)> PropertyResources = new()
    {
        ["id"] = ("SubscriptionsIdProperty", JsonValue.Create(1)),
        ["name"] = ("SubscriptionsNameProperty", JsonValue.Create("Pro")),
        ["type"] = ("SubscriptionsTypeProperty", JsonValue.Create("Pro")),
        ["price"] = ("SubscriptionsPriceProperty", JsonValue.Create(19.90m)),
        ["billingPeriod"] = ("SubscriptionsBillingPeriodProperty", JsonValue.Create("Monthly")),
        ["maxOlderAdults"] = ("SubscriptionsMaxOlderAdultsProperty", JsonValue.Create(3)),
        ["maxFamilyMembers"] = ("SubscriptionsMaxFamilyMembersProperty", JsonValue.Create(5)),
        ["maxStorageMb"] = ("SubscriptionsMaxStorageMbProperty", JsonValue.Create(2048)),
        ["pdfExport"] = ("SubscriptionsPdfExportProperty", JsonValue.Create(true)),
        ["emailReminders"] = ("SubscriptionsEmailRemindersProperty", JsonValue.Create(true)),
        ["active"] = ("SubscriptionsActiveProperty", JsonValue.Create(true)),
        ["userId"] = ("SubscriptionsUserIdProperty", JsonValue.Create(1)),
        ["planId"] = ("SubscriptionsPlanIdProperty", JsonValue.Create(2)),
        ["startDate"] = ("SubscriptionsStartDateProperty", JsonValue.Create("2026-11-27T15:00:00Z")),
        ["endDate"] = ("SubscriptionsEndDateProperty", JsonValue.Create("2026-12-27T15:00:00Z")),
        ["status"] = ("SubscriptionsStatusProperty", null),
        ["subscriptionId"] = ("SubscriptionsSubscriptionIdProperty", JsonValue.Create(1)),
        ["amount"] = ("SubscriptionsAmountProperty", JsonValue.Create(19.90m)),
        ["paymentMethod"] = ("SubscriptionsPaymentMethodProperty", JsonValue.Create("CreditCard")),
        ["transactionId"] = ("SubscriptionsTransactionIdProperty", JsonValue.Create("chr_test_Fx8VcQ1pOyu2Lqhd")),
        ["paidAt"] = ("SubscriptionsPaidAtProperty", JsonValue.Create("2026-11-27T15:01:00Z")),
        ["token"] = ("SubscriptionsTokenProperty", JsonValue.Create("tkn_test_0CjjdWhFpEAZlxlz"))
    };

    /// <summary>
    ///     Localizes the summary, description, operation id and response descriptions of the Subscriptions operations.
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
            !Controllers.Contains(action.ControllerName) || !Operations.Contains(action.ActionName))
            return Task.CompletedTask;

        var localizer = context.ApplicationServices.GetRequiredService<IStringLocalizer<SharedResource>>();
        operation.OperationId = action.ActionName;
        operation.Summary = localizer[$"Subscriptions{action.ActionName}Summary"].Value;
        operation.Description = localizer[$"Subscriptions{action.ActionName}Description"].Value;
        if (operation.Responses is null) return Task.CompletedTask;

        foreach (var (statusCode, response) in operation.Responses)
        {
            if (CommonResponses.TryGetValue(statusCode, out var resourceKey) && response is OpenApiResponse openApiResponse)
                openApiResponse.Description = localizer[resourceKey].Value;
        }

        return Task.CompletedTask;
    }

    /// <summary>
    ///     Localizes the description of the Subscriptions resource schemas and adds examples to their properties.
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
