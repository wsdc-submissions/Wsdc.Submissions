using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;

namespace Wsdc.Submissions.Services.Validators.Helpers;

/// <summary>
/// Whether a round is required, optional or prohibited at a given tier.
/// </summary>
public enum RoundRequirement
{
    /// <summary>The round must not be held at this tier.</summary>
    Prohibited,

    /// <summary>The round may be held at the event's discretion.</summary>
    Optional,

    /// <summary>The round must be held.</summary>
    Required
}

/// <summary>
/// The contest tier of a division and the rounds it must run.
/// </summary>
/// <param name="Tier">Tier number, 1 through 6.</param>
/// <param name="LeaderCount">Unique leaders in the division's first round.</param>
/// <param name="FollowerCount">Unique followers in the division's first round.</param>
/// <param name="MayWaiveARound">
/// Whether the division qualifies for the 10% allowance, letting it run the previous tier's
/// round structure for planning stability.
/// </param>
public readonly record struct TierProfile(int Tier, int LeaderCount, int FollowerCount, bool MayWaiveARound);

/// <summary>
/// Applies Chart 5 tier sizing and Chart 6 round requirements from the WSDC registry rules.
/// </summary>
public static class TierCalculator
{
    /// <summary>
    /// Inclusive upper bound of unique competitors per role for tiers 1 through 5. Tier 6 is
    /// unbounded.
    /// </summary>
    private static readonly int[] TierUpperBounds = [10, 19, 39, 79, 129];

    /// <summary>The smallest contest size that earns a tier at all.</summary>
    public const int MinimumTieredRoleCount = 5;

    /// <summary>
    /// Determines the tier of a division from the unique competitors in each role.
    /// </summary>
    /// <remarks>
    /// Where leaders and followers fall into different tiers, the higher tier governs the number
    /// of rounds (WSDC 3.3.2).
    /// </remarks>
    public static TierProfile Profile(Division division)
    {
        var (leaders, followers) = CountRolesInFirstRound(division);

        var tier = Math.Max(TierFor(leaders), TierFor(followers));
        var largestRole = Math.Max(leaders, followers);

        return new TierProfile(tier, leaders, followers, QualifiesForWaiver(tier, largestRole));
    }

    /// <summary>
    /// The tier a single role's competitor count falls into.
    /// </summary>
    public static int TierFor(int roleCount)
    {
        for (var index = 0; index < TierUpperBounds.Length; index++)
        {
            if (roleCount <= TierUpperBounds[index])
            {
                return index + 1;
            }
        }

        return TierUpperBounds.Length + 1;
    }

    /// <summary>
    /// Whether a division may waive a round because it only just reached its tier.
    /// </summary>
    /// <remarks>
    /// A registry event may waive a round when the largest role is no more than 10% over the
    /// previous tier's maximum. The threshold is rounded, matching the worked example in the
    /// rules where a Tier 4 contest with 43 followers may run prelims and finals only
    /// (39 x 1.10 = 42.9, rounded to 43).
    /// </remarks>
    public static bool QualifiesForWaiver(int tier, int largestRoleCount)
    {
        if (tier <= 1)
        {
            return false;
        }

        var previousTierMaximum = TierUpperBounds[tier - 2];
        var threshold = (int)Math.Round(previousTierMaximum * 1.10, MidpointRounding.AwayFromZero);

        return largestRoleCount <= threshold;
    }

    /// <summary>
    /// The requirement for a round type at a given tier.
    /// </summary>
    /// <param name="tier">Tier number, 1 through 6.</param>
    /// <param name="roundType">The round being considered.</param>
    /// <param name="rolesAreUneven">
    /// Whether the division has different numbers of leaders and followers. At Tier 1 a prelim
    /// is only permitted to even out uneven roles.
    /// </param>
    public static RoundRequirement RequirementFor(int tier, RoundType roundType, bool rolesAreUneven)
    {
        return roundType switch
        {
            RoundType.Finals => RoundRequirement.Required,

            RoundType.Prelims => tier switch
            {
                1 => rolesAreUneven ? RoundRequirement.Optional : RoundRequirement.Prohibited,
                2 => RoundRequirement.Optional,
                _ => RoundRequirement.Required
            },

            // Quarters are never required; they become permissible from Tier 4 upward.
            RoundType.Quarters => tier >= 4 ? RoundRequirement.Optional : RoundRequirement.Prohibited,

            RoundType.Semis => tier switch
            {
                <= 2 => RoundRequirement.Prohibited,
                3 => RoundRequirement.Optional,
                _ => RoundRequirement.Required
            },

            _ => RoundRequirement.Optional
        };
    }

    /// <summary>
    /// Counts unique competitors in each role from the division's first round, which is the
    /// round the tier is sized from.
    /// </summary>
    public static (int Leaders, int Followers) CountRolesInFirstRound(Division division)
    {
        var firstRound = division.Rounds?.FirstOrDefault();

        if (firstRound?.Competitors == null)
        {
            return (0, 0);
        }

        var participants = firstRound.Competitors
            .SelectMany(competitor => competitor.Participants ?? [])
            .ToList();

        return (CountDistinct(participants, ParticipantType.Leader),
                CountDistinct(participants, ParticipantType.Follower));
    }

    /// <summary>
    /// Counts distinct competitors in a role, preferring the WSDC ID and falling back to the
    /// correlation ID or name when one has not been assigned.
    /// </summary>
    private static int CountDistinct(List<Participant> participants, ParticipantType role)
    {
        return participants
            .Where(p => p.Type == role)
            .Select(p => !string.IsNullOrEmpty(p.WsdcId) ? $"w:{p.WsdcId}"
                : !string.IsNullOrEmpty(p.CorrelationId) ? $"c:{p.CorrelationId}"
                : $"n:{p.Name}")
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
    }
}
