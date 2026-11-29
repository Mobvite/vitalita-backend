using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Vitalita.API.IntegrationTests.Infrastructure;

namespace Vitalita.API.IntegrationTests;

/// <summary>Platform endpoints: GET /health (Render health check) and the public API documentation.</summary>
[Collection(ApiCollection.Name)]
public sealed class HealthAndDocsTests(VitalitaApiFactory factory)
{
    private readonly HttpClient _client =
        factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

    [Fact]
    public async Task Health_IsAnonymous_AndReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Healthy", json.RootElement.GetProperty("status").GetString());
    }

    [Fact]
    public async Task OpenApiDocument_DocumentsHealth_AndRootRedirectsToScalar()
    {
        var document = await _client.GetAsync("/openapi/v1.json");
        Assert.Equal(HttpStatusCode.OK, document.StatusCode);
        using var json = JsonDocument.Parse(await document.Content.ReadAsStringAsync());
        var health = json.RootElement.GetProperty("paths").GetProperty("/health").GetProperty("get");
        Assert.Equal("Health check", health.GetProperty("summary").GetString());
        Assert.False(health.TryGetProperty("security", out _));

        var root = await _client.GetAsync("/");
        Assert.Equal(HttpStatusCode.Redirect, root.StatusCode);
        Assert.Equal("/scalar", root.Headers.Location?.ToString());

        var scalar = await factory.CreateClient().GetAsync("/scalar");
        Assert.Equal(HttpStatusCode.OK, scalar.StatusCode);
        Assert.Equal("text/html", scalar.Content.Headers.ContentType?.MediaType);
        Assert.Contains("Vitalita API", await scalar.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/swagger/index.html")).StatusCode);
    }

    [Theory]
    [InlineData("/api/v1/authentication/sign-up", "post")]
    [InlineData("/api/v1/authentication/sign-in", "post")]
    [InlineData("/api/v1/plans", "get")]
    public async Task OpenApiDocument_PublicOperations_HaveNoSecurity(string path, string method)
    {
        using var json = JsonDocument.Parse(await _client.GetStringAsync("/openapi/v1.json"));

        var operation = json.RootElement.GetProperty("paths").GetProperty(path).GetProperty(method);
        Assert.False(operation.TryGetProperty("security", out _));
    }

    [Fact]
    public async Task OpenApiDocument_DoesNotLeakTheCancellationTokenComment()
    {
        var document = await _client.GetStringAsync("/openapi/v1.json");

        Assert.DoesNotContain("cancel the asynchronous", document, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task OpenApiDocument_DeclaresBearer_AndTheInvitationLookupAsOptional()
    {
        using var json = JsonDocument.Parse(await _client.GetStringAsync("/openapi/v1.json"));
        var root = json.RootElement;

        var scheme = root.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");
        Assert.Equal("bearer", scheme.GetProperty("scheme").GetString());

        // An empty requirement ({}) means the operation can be called without a token.
        var lookup = root.GetProperty("paths").GetProperty("/api/v1/family-access").GetProperty("get")
            .GetProperty("security");
        Assert.Contains(lookup.EnumerateArray(), requirement => !requirement.EnumerateObject().Any());

        var me = root.GetProperty("paths").GetProperty("/api/v1/authentication/me").GetProperty("get")
            .GetProperty("security");
        Assert.All(me.EnumerateArray(), requirement => Assert.True(requirement.TryGetProperty("Bearer", out _)));
    }
}
