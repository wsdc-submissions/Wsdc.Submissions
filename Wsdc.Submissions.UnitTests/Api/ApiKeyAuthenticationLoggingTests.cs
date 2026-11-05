using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Shouldly;
using Wsdc.Submissions.Apps.RestAPI.Logging;
using Wsdc.Submissions.Apps.RestAPI.Middleware;
using Wsdc.Submissions.Models.Domain;
using Wsdc.Submissions.Repositories.Abstract;

namespace Wsdc.Submissions.UnitTests.Api;

/// <summary>
/// Authenticated requests stamp the portal user onto logs emitted while the request is in progress.
/// </summary>
public class ApiKeyAuthenticationLoggingTests
{
    private const int SubjectId = 16;
    private const string SubjectName = "Audit Subject";
    private const string SubjectEmail = "audit@wsdc.example";
    private const string ApiKey = "wsk_audit_plain_key_should_not_appear";

    [Fact]
    public async Task AuthenticatedRequest_StampsSubjectOnLogsInsideTheRequest()
    {
        var events = new List<LogEvent>();
        var logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Sink(new CollectingSink(events))
            .CreateLogger();

        var middleware = new ApiKeyAuthenticationMiddleware(
            _ =>
            {
                logger.Information("handled");
                return Task.CompletedTask;
            },
            NullLogger<ApiKeyAuthenticationMiddleware>.Instance);

        var context = new DefaultHttpContext();
        context.Request.Path = "/api/results/validate";
        context.Request.Headers.Authorization = "Bearer " + ApiKey;

        await middleware.InvokeAsync(context, new StubAccountRepository(CreateAccount()));

        var logged = events.ShouldHaveSingleItem();
        Scalar(logged, RequestSubjectLog.SubjectId).ShouldBe(SubjectId);
        Scalar(logged, RequestSubjectLog.SubjectName).ShouldBe(SubjectName);
        Scalar(logged, RequestSubjectLog.SubjectEmail).ShouldBe(SubjectEmail);
        EventText(logged).ShouldNotContain(ApiKey);

        logger.Information("after");
        events.Last().Properties.ContainsKey(RequestSubjectLog.SubjectId).ShouldBeFalse();
    }

    [Fact]
    public async Task MissingAuthorization_DoesNotCallNextOrStampASubject()
    {
        var events = new List<LogEvent>();
        var logger = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .WriteTo.Sink(new CollectingSink(events))
            .CreateLogger();
        var nextCalled = false;

        var middleware = new ApiKeyAuthenticationMiddleware(
            _ =>
            {
                nextCalled = true;
                logger.Information("handled");
                return Task.CompletedTask;
            },
            NullLogger<ApiKeyAuthenticationMiddleware>.Instance);

        var context = new DefaultHttpContext();
        context.Request.Path = "/api/results/validate";

        await middleware.InvokeAsync(context, new StubAccountRepository(CreateAccount()));

        nextCalled.ShouldBeFalse();
        logger.Information("after");
        events.ShouldAllBe(logged => !logged.Properties.ContainsKey(RequestSubjectLog.SubjectId));
        events.ShouldAllBe(logged => !EventText(logged).Contains(ApiKey, StringComparison.Ordinal));
    }

    private static Account CreateAccount()
    {
        return new Account
        {
            Id = SubjectId,
            Name = SubjectName,
            Email = SubjectEmail,
            HashedApiKey = BCrypt.Net.BCrypt.HashPassword(ApiKey),
            ApiKeyHashLookup = "unused-by-the-stub",
            IsActive = true
        };
    }

    private static object? Scalar(LogEvent logged, string name)
    {
        return logged.Properties[name].ShouldBeOfType<ScalarValue>().Value;
    }

    private static string EventText(LogEvent logged)
    {
        return logged.RenderMessage() + " " + string.Join(" ", logged.Properties.Values);
    }

    private sealed class StubAccountRepository : IAccountRepository
    {
        private readonly Account _account;

        public StubAccountRepository(Account account)
        {
            _account = account;
        }

        public Task<Account?> GetByApiKeyHashAsync(string apiKeyHashLookup)
        {
            return Task.FromResult<Account?>(_account);
        }
    }

    private sealed class CollectingSink : ILogEventSink
    {
        private readonly List<LogEvent> _events;

        public CollectingSink(List<LogEvent> events)
        {
            _events = events;
        }

        public void Emit(LogEvent logEvent)
        {
            _events.Add(logEvent);
        }
    }
}
