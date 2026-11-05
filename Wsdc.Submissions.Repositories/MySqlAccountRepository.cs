using MySqlConnector;
using Microsoft.Extensions.Logging;
using Wsdc.Submissions.Models.Domain;
using Wsdc.Submissions.Repositories.Abstract;

namespace Wsdc.Submissions.Repositories;

/// <summary>
/// Loads a submissions account from the admin UI <c>wsdc.users</c> table.
/// The presented key is not logged.
/// The configured database user can write. This class runs only the lookup SELECT.
/// </summary>
public class MySqlAccountRepository : IAccountRepository
{
    private readonly string _connectionString;
    private readonly ILogger<MySqlAccountRepository> _logger;

    /////////////////////////////////////////////
    // SQL
    /////////////////////////////////////////////

    private const string FindByLookupSql =
        "SELECT id, name, email, api_key_hash, api_key_lookup, roles " +
        "FROM wsdc.users WHERE api_key_lookup = @lookup LIMIT 1";

    /// <summary>
    /// Creates a repository that reads portal users from the given MySQL connection.
    /// </summary>
    public MySqlAccountRepository(string connectionString, ILogger<MySqlAccountRepository> logger)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("A portal database connection string is required.", nameof(connectionString));
        }

        _connectionString = connectionString;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc/>
    public async Task<Account?> GetByApiKeyHashAsync(string apiKeyHashLookup)
    {
        if (string.IsNullOrWhiteSpace(apiKeyHashLookup))
        {
            _logger.LogDebug("API key hash lookup value is empty");
            return null;
        }

        await using var connection = new MySqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand(FindByLookupSql, connection);
        command.Parameters.Add("@lookup", MySqlDbType.VarChar).Value = apiKeyHashLookup;

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            _logger.LogDebug("No portal user found for API key hash lookup");
            return null;
        }

        // users.id is an unsigned int. Convert so the driver can hand back either a signed or unsigned value.
        var userId = Convert.ToInt32(reader.GetValue(reader.GetOrdinal("id")));
        var roles = reader.IsDBNull(reader.GetOrdinal("roles"))
            ? null
            : reader.GetString(reader.GetOrdinal("roles"));

        if (!PortalRoles.HasSubmissionsApiRole(roles))
        {
            _logger.LogWarning(
                "API key revoked because portal user {UserId} does not have the SubmissionsApi role",
                userId);
            return null;
        }

        var hashedApiKey = ReadRequiredString(reader, "api_key_hash");
        var lookup = ReadRequiredString(reader, "api_key_lookup");
        var name = ReadRequiredString(reader, "name");
        var email = ReadRequiredString(reader, "email");

        if (hashedApiKey == null || lookup == null || name == null || email == null)
        {
            _logger.LogWarning("Portal user {UserId} has an incomplete API key record", userId);
            return null;
        }

        return new Account
        {
            Id = userId,
            Name = name,
            Email = email,
            HashedApiKey = hashedApiKey,
            ApiKeyHashLookup = lookup,
            IsActive = true
        };
    }

    /////////////////////////////////////////////
    // PRIVATE METHODS
    /////////////////////////////////////////////

    /// <summary>
    /// Reads a non-blank string column. Returns null when the column is null or blank.
    /// </summary>
    private static string? ReadRequiredString(MySqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        if (reader.IsDBNull(ordinal))
        {
            return null;
        }

        var value = reader.GetString(ordinal);
        return string.IsNullOrWhiteSpace(value) ? null : value;
    }
}
