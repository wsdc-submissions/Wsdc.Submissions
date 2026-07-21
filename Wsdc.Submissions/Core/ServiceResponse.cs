namespace Wsdc.Submissions.Core;

/// <summary>
/// Generic response wrapper for service operations.
/// </summary>
/// <remarks>
/// Errors and warnings are separate channels. Errors block the operation; warnings are findings
/// the WSDC needs to follow up on but which do not prevent a submission from being accepted, so
/// a successful response can carry both <see cref="Data"/> and <see cref="Warnings"/>.
/// </remarks>
/// <typeparam name="T">Type of the response data payload</typeparam>
public class ServiceResponse<T>
{
    /// <summary>
    /// The response data payload (null when HasErrors is true)
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Indicates whether the operation encountered blocking errors
    /// </summary>
    public bool HasErrors { get; set; }

    /// <summary>
    /// Indicates whether the operation produced non-blocking warnings
    /// </summary>
    public bool HasWarnings => Warnings.Count > 0;

    /// <summary>
    /// Blocking errors that prevented the operation from succeeding
    /// </summary>
    public List<ServiceError> Errors { get; set; } = new();

    /// <summary>
    /// Non-blocking findings. Present on successful responses as well as failed ones.
    /// </summary>
    public List<ServiceError> Warnings { get; set; } = new();

    /// <summary>
    /// Creates a successful response with data, and optionally non-blocking warnings
    /// </summary>
    public static ServiceResponse<T> Success(T data, List<ServiceError>? warnings = null)
    {
        return new ServiceResponse<T>
        {
            Data = data,
            HasErrors = false,
            Errors = new List<ServiceError>(),
            Warnings = warnings ?? new List<ServiceError>()
        };
    }

    /// <summary>
    /// Creates a failed response with errors, and optionally non-blocking warnings
    /// </summary>
    public static ServiceResponse<T> Failure(List<ServiceError> errors, List<ServiceError>? warnings = null)
    {
        return new ServiceResponse<T>
        {
            Data = default,
            HasErrors = true,
            Errors = errors,
            Warnings = warnings ?? new List<ServiceError>()
        };
    }

    /// <summary>
    /// Creates a failed response with a single error
    /// </summary>
    public static ServiceResponse<T> Failure(ServiceError error)
    {
        return Failure(new List<ServiceError> { error });
    }

    /// <summary>
    /// Creates a failed response with error details
    /// </summary>
    public static ServiceResponse<T> Failure(string errorCode, string message, string? propertyPath = null, ErrorSeverity severity = ErrorSeverity.Error)
    {
        return Failure(new ServiceError(errorCode, message, propertyPath, severity));
    }
}
