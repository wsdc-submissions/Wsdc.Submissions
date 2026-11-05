using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Shouldly;

namespace Wsdc.Submissions.UnitTests.Api;

/// <summary>
/// Guards the OpenAPI document. Swagger generation runs the schema filters and the request
/// example provider, so a model rename that breaks either surfaces here rather than at runtime.
/// </summary>
/// <remarks>
/// Tagged as Integration because these boot a real web host. Hosting from a repo on a WSL
/// filesystem driven by a Windows SDK hangs during startup, so exclude them when running that
/// way: <c>dotnet test --filter "Category!=Integration"</c>. They run normally on a native
/// Windows or Linux toolchain.
/// </remarks>
[Trait("Category", "Integration")]
public class SwaggerGenerationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public SwaggerGenerationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task SwaggerDocument_IsGenerated()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");

        response.StatusCode.ShouldBe(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SwaggerDocument_ExposesBothSubmissionEndpoints()
    {
        var document = await GetSwaggerDocumentAsync();

        var paths = document.RootElement.GetProperty("paths");

        paths.TryGetProperty("/api/results/validate", out _).ShouldBeTrue();
        paths.TryGetProperty("/api/results/submit", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task SwaggerDocument_DefinesRenamedScoringEntrySchema()
    {
        var document = await GetSwaggerDocumentAsync();

        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");

        schemas.TryGetProperty("ScoringEntry", out var scoringEntry).ShouldBeTrue();
        schemas.TryGetProperty("Judge", out _).ShouldBeFalse();

        var properties = scoringEntry.GetProperty("properties");
        properties.TryGetProperty("judgeWsdcId", out _).ShouldBeTrue();
        properties.TryGetProperty("judgeName", out _).ShouldBeTrue();
        properties.TryGetProperty("judgeType", out _).ShouldBeTrue();
        properties.TryGetProperty("correlationId", out _).ShouldBeTrue();
    }

    [Fact]
    public async Task SwaggerDocument_AppliesJudgeScoreSchemaFilter()
    {
        var document = await GetSwaggerDocumentAsync();

        var score = document.RootElement
            .GetProperty("components")
            .GetProperty("schemas")
            .GetProperty("ScoringEntry")
            .GetProperty("properties")
            .GetProperty("score");

        // The filter attaches a oneOf describing the prelim enum and the finals pattern.
        score.TryGetProperty("oneOf", out var oneOf).ShouldBeTrue();
        oneOf.GetArrayLength().ShouldBe(2);
    }

    [Fact]
    public async Task SwaggerDocument_ReflectsModelFieldsRemovedFromTheDataModel()
    {
        var document = await GetSwaggerDocumentAsync();

        var schemas = document.RootElement.GetProperty("components").GetProperty("schemas");

        var eventProperties = schemas.GetProperty("Event").GetProperty("properties");
        eventProperties.TryGetProperty("timeZone", out _).ShouldBeFalse();
        eventProperties.TryGetProperty("eventName", out _).ShouldBeTrue();
        eventProperties.TryGetProperty("eventStartDate", out _).ShouldBeTrue();
        eventProperties.TryGetProperty("eventEndDate", out _).ShouldBeTrue();

        var divisionProperties = schemas.GetProperty("Division").GetProperty("properties");
        divisionProperties.TryGetProperty("typeSecondary", out _).ShouldBeFalse();

        var competitorProperties = schemas.GetProperty("Competitor").GetProperty("properties");
        competitorProperties.TryGetProperty("scoringEntries", out _).ShouldBeTrue();
        competitorProperties.TryGetProperty("judges", out _).ShouldBeFalse();
    }

    private async Task<JsonDocument> GetSwaggerDocumentAsync()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/swagger/v1/swagger.json");

        response.EnsureSuccessStatusCode();

        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }
}
