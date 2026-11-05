using System.Text;

namespace Wsdc.Submissions.Apps.RestAPI.Middleware;

/// <summary>
/// Buffers the response body for validation and submission so the request log can record it.
/// </summary>
public class SubmissionResponseLoggingMiddleware
{
    private readonly RequestDelegate _next;

    /////////////////////////////////////////////
    // ROUTES
    /////////////////////////////////////////////

    public const string ResponseBodyItemKey = "ResponseBody";
    private const string ValidatePath = "/api/results/validate";
    private const string SubmitPath = "/api/results/submit";

    public SubmissionResponseLoggingMiddleware(RequestDelegate next)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
    }

    /// <summary>
    /// Captures the response text for the two result posts. Every other request is passed through.
    /// </summary>
    public async Task InvokeAsync(HttpContext context)
    {
        if (!IsResultPost(context.Request))
        {
            await _next(context);
            return;
        }

        var originalBody = context.Response.Body;
        var buffer = new MemoryStream();
        context.Response.Body = buffer;

        try
        {
            await _next(context);
        }
        finally
        {
            buffer.Position = 0;
            using (var reader = new StreamReader(buffer, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true))
            {
                context.Items[ResponseBodyItemKey] = await reader.ReadToEndAsync();
            }

            buffer.Position = 0;
            context.Response.Body = originalBody;
            await buffer.CopyToAsync(originalBody);
            await buffer.DisposeAsync();
        }
    }

    /////////////////////////////////////////////
    // PRIVATE METHODS
    /////////////////////////////////////////////

    /// <summary>
    /// True for the validation and submission posts.
    /// </summary>
    private static bool IsResultPost(HttpRequest request)
    {
        if (!HttpMethods.IsPost(request.Method))
        {
            return false;
        }

        var path = request.Path.Value ?? string.Empty;
        return path.Equals(ValidatePath, StringComparison.OrdinalIgnoreCase)
            || path.Equals(SubmitPath, StringComparison.OrdinalIgnoreCase);
    }
}
