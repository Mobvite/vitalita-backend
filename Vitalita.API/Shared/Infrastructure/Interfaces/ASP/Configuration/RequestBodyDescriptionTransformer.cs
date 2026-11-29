using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Vitalita.API.Shared.Infrastructure.Interfaces.ASP.Configuration;

/// <summary>
///     Removes the request body descriptions that come from the XML comments of the controllers.
/// </summary>
/// <remarks>
///     The XML comment generator of <c>Microsoft.AspNetCore.OpenApi</c> uses the text of the last documented parameter,
///     the <c>CancellationToken</c>, as the description of the request body. The body is already described by the
///     localized description of its resource schema. It runs as a document transformer, after every operation
///     transformer.
/// </remarks>
public static class RequestBodyDescriptionTransformer
{
    /// <summary>
    ///     OpenAPI document transformer entry point.
    /// </summary>
    /// <param name="document">The OpenAPI document.</param>
    /// <param name="context">The transformer context.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A completed task.</returns>
    public static Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        var operations = document.Paths.Values.SelectMany(path => path.Operations?.Values.AsEnumerable() ?? []);
        foreach (var operation in operations)
        {
            if (operation.RequestBody is OpenApiRequestBody body) body.Description = null;
        }

        return Task.CompletedTask;
    }
}
