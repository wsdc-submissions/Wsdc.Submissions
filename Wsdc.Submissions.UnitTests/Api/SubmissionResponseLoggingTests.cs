using System.Text;
using Microsoft.AspNetCore.Http;
using Shouldly;
using Wsdc.Submissions.Apps.RestAPI.Middleware;

namespace Wsdc.Submissions.UnitTests.Api;

/// <summary>
/// Validation and submission responses are kept for the request log. Other routes are not buffered.
/// </summary>
public class SubmissionResponseLoggingTests
{
    [Fact]
    public async Task ValidatePost_StoresTheResponseSentToTheClient()
    {
        const string body = """{"hasErrors":false,"data":{"eventId":"abc"}}""";

        var captured = await InvokeAsync(HttpMethods.Post, "/api/results/validate", body);

        captured.Stored.ShouldBe(body);
        captured.SentToClient.ShouldBe(body);
    }

    [Fact]
    public async Task SubmitPost_StoresTheResponseSentToTheClient()
    {
        const string body = """<result hasErrors="true" />""";

        var captured = await InvokeAsync(HttpMethods.Post, "/api/results/submit", body);

        captured.Stored.ShouldBe(body);
        captured.SentToClient.ShouldBe(body);
    }

    [Fact]
    public async Task HealthGet_DoesNotStoreAResponseBody()
    {
        const string body = "Healthy";

        var captured = await InvokeAsync(HttpMethods.Get, "/health", body);

        captured.Stored.ShouldBeNull();
        captured.SentToClient.ShouldBe(body);
    }

    private static async Task<(string? Stored, string SentToClient)> InvokeAsync(string method, string path, string body)
    {
        var clientBody = new MemoryStream();
        var context = new DefaultHttpContext();
        context.Request.Method = method;
        context.Request.Path = path;
        context.Response.Body = clientBody;

        var middleware = new SubmissionResponseLoggingMiddleware(async httpContext =>
        {
            var bytes = Encoding.UTF8.GetBytes(body);
            await httpContext.Response.Body.WriteAsync(bytes);
        });

        await middleware.InvokeAsync(context);

        context.Items.TryGetValue(SubmissionResponseLoggingMiddleware.ResponseBodyItemKey, out var stored);
        clientBody.Position = 0;
        var sent = await new StreamReader(clientBody, Encoding.UTF8).ReadToEndAsync();
        return (stored as string, sent);
    }
}
