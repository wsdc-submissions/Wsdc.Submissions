namespace Wsdc.Submissions.Repositories;

/// <summary>
/// Reads the comma-separated role list stored on a portal user.
/// Matching is an exact token match. A role name that merely contains another name does not match.
/// </summary>
public static class PortalRoles
{
    /////////////////////////////////////////////
    // ROLE NAMES
    /////////////////////////////////////////////

    public const string SubmissionsApi = "SubmissionsApi";

    /// <summary>
    /// True when the portal role list contains SubmissionsApi as its own token.
    /// </summary>
    public static bool HasSubmissionsApiRole(string? roles)
    {
        if (string.IsNullOrWhiteSpace(roles))
        {
            return false;
        }

        foreach (var role in roles.Split(','))
        {
            if (string.Equals(role.Trim(), SubmissionsApi, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
