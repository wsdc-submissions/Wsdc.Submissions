using Serilog;
using Serilog.Context;
using Wsdc.Submissions.Models.Domain;

namespace Wsdc.Submissions.Apps.RestAPI.Logging;

/// <summary>
/// Puts the authenticated portal user on Serilog events for the current request.
/// </summary>
public static class RequestSubjectLog
{
    /////////////////////////////////////////////
    // PROPERTY NAMES
    /////////////////////////////////////////////

    public const string SubjectId = "SubjectId";
    public const string SubjectName = "SubjectName";
    public const string SubjectEmail = "SubjectEmail";
    public const string AccountItemKey = "Account";

    /// <summary>
    /// Reads the account stored by authentication, or null when this request is anonymous.
    /// </summary>
    public static Account? Read(HttpContext context)
    {
        return context.Items[AccountItemKey] as Account;
    }

    /// <summary>
    /// Pushes the account id, name, and email onto the Serilog log context.
    /// Dispose the result when the request work finishes.
    /// </summary>
    public static IDisposable BeginScope(Account account)
    {
        return new Scope(
            LogContext.PushProperty(SubjectId, account.Id),
            LogContext.PushProperty(SubjectName, account.Name),
            LogContext.PushProperty(SubjectEmail, account.Email));
    }

    /// <summary>
    /// Pushes the authenticated account when one is present. Otherwise the scope changes nothing.
    /// </summary>
    public static IDisposable BeginScope(HttpContext context)
    {
        var account = Read(context);
        return account is null ? NullScope.Instance : BeginScope(account);
    }

    /// <summary>
    /// Copies the account onto a Serilog request-completion event.
    /// </summary>
    public static void Apply(IDiagnosticContext diagnosticContext, Account account)
    {
        diagnosticContext.Set(SubjectId, account.Id);
        diagnosticContext.Set(SubjectName, account.Name);
        diagnosticContext.Set(SubjectEmail, account.Email);
    }

    /////////////////////////////////////////////
    // SCOPE
    /////////////////////////////////////////////

    private sealed class Scope : IDisposable
    {
        private readonly IDisposable _id;
        private readonly IDisposable _name;
        private readonly IDisposable _email;

        public Scope(IDisposable id, IDisposable name, IDisposable email)
        {
            _id = id;
            _name = name;
            _email = email;
        }

        public void Dispose()
        {
            _email.Dispose();
            _name.Dispose();
            _id.Dispose();
        }
    }

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();

        public void Dispose()
        {
        }
    }
}
