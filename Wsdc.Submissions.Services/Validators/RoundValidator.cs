using FluentValidation;
using FluentValidation.Results;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;
using Wsdc.Submissions.Services.Validators.Helpers;

namespace Wsdc.Submissions.Services.Validators;

/// <summary>
/// Validator for Round DTO.
/// </summary>
/// <remarks>
/// The round owns every rule that depends on its type. Preliminary-type rounds carry one entry
/// per dancer and use callback point values; final rounds carry one entry per couple and use
/// placements.
/// </remarks>
public class RoundValidator : AbstractValidator<Round>
{
    public RoundValidator()
    {
        RuleFor(x => x.Type)
            .Must(type => Enum.IsDefined(type) && type != RoundType.Undefined)
            .WithMessage("Round type must be 'Prelims', 'Quarters', 'Semis', or 'Finals'")
            .WithErrorCode(ValidationErrorCodes.RoundTypeInvalid);

        RuleFor(x => x.ScoreCaptureType)
            .Must(type => Enum.IsDefined(type) && type != ScoreCaptureType.Undefined)
            .WithMessage("Score capture type must be 'Paper' or 'Digital'")
            .WithErrorCode(ValidationErrorCodes.ScoreCaptureTypeInvalid);

        RuleFor(x => x.Competitors)
            .NotNull()
            .WithMessage("Competitors list is required")
            .WithErrorCode(ValidationErrorCodes.CompetitorsRequired);

        When(x => x.Competitors != null, () =>
        {
            RuleForEach(x => x.Competitors)
                .SetValidator(new CompetitorValidator());

            // Rules spanning the whole round, regardless of type.
            RuleFor(x => x)
                .Custom((round, context) =>
                {
                    ValidateAmbiguousDuplicateNames(round, context);
                    ValidateRawScorerPerCompetitor(round, context);
                });

            // Preliminary-type rounds: one entry per dancer.
            When(x => IsPreliminary(x.Type), () =>
            {
                RuleFor(x => x)
                    .Custom((round, context) =>
                    {
                        ValidatePrelimCompetitorCounts(round, context);
                        ValidatePrelimScores(round, context);
                        ValidateSingleParticipant(round, context);
                        ValidateCallbackRequired(round, context);
                        ValidateAlternateLimits(round, context);
                        ValidateRankUniquenessPerRole(round, context);
                        ValidateRawScorerRoleExclusivity(round, context);
                    });
            });

            // Final rounds: one entry per couple.
            When(x => x.Type == RoundType.Finals, () =>
            {
                RuleFor(x => x)
                    .Custom((round, context) =>
                    {
                        ValidateFinalsCompetitorCount(round, context);
                        ValidateFinalsScores(round, context);
                        ValidateLeaderFollowerPairs(round, context);
                        ValidateCallbackNotAllowed(round, context);
                        ValidateRankUniqueness(round, context);
                    });
            });
        });
    }

    /// <summary>
    /// Whether the round type is one of the preliminary stages.
    /// </summary>
    private static bool IsPreliminary(RoundType type)
    {
        return type is RoundType.Prelims or RoundType.Quarters or RoundType.Semis;
    }

    /// <summary>
    /// Adds a failure carrying an error code, which the two-argument AddFailure overload drops.
    /// </summary>
    private static void AddFailure(
        ValidationContext<Round> context,
        string propertyPath,
        string errorCode,
        string message)
    {
        context.AddFailure(new ValidationFailure(propertyPath, message) { ErrorCode = errorCode });
    }

    #region Competitor counts

    /// <summary>
    /// Preliminary rounds need ten entries overall and five unique competitors in each role.
    /// </summary>
    private static void ValidatePrelimCompetitorCounts(Round round, ValidationContext<Round> context)
    {
        if (round.Competitors.Count < ValidationConstants.MinPrelimCompetitors)
        {
            AddFailure(context, "Competitors", ValidationErrorCodes.CompetitorsTooFew,
                $"A {round.Type} round must have at least {ValidationConstants.MinPrelimCompetitors} competitors");
        }

        foreach (var role in new[] { ParticipantType.Leader, ParticipantType.Follower })
        {
            var count = round.Competitors
                .SelectMany(c => c.Participants ?? [])
                .Count(p => p.Type == role);

            if (count < ValidationConstants.MinCompetitorsPerRole)
            {
                AddFailure(context, "Competitors", ValidationErrorCodes.CompetitorsTooFewPerRole,
                    $"A {round.Type} round must have at least {ValidationConstants.MinCompetitorsPerRole} {role}s, found {count}");
            }
        }
    }

    /// <summary>
    /// Final rounds need five couples, which is five unique leaders and five unique followers.
    /// </summary>
    private static void ValidateFinalsCompetitorCount(Round round, ValidationContext<Round> context)
    {
        if (round.Competitors.Count < ValidationConstants.MinFinalsCompetitors)
        {
            AddFailure(context, "Competitors", ValidationErrorCodes.CompetitorsTooFew,
                $"A Finals round must have at least {ValidationConstants.MinFinalsCompetitors} competitors");
        }
    }

    #endregion

    #region Scores

    /// <summary>
    /// Preliminary scores must be one of the WSDC callback point values.
    /// </summary>
    private static void ValidatePrelimScores(Round round, ValidationContext<Round> context)
    {
        ForEachScoringEntry(round, (path, entry) =>
        {
            if (string.IsNullOrEmpty(entry.Score)) return;

            if (!ValidationPatterns.PrelimScore().IsMatch(entry.Score))
            {
                AddFailure(context, path, ValidationErrorCodes.PrelimScoreInvalid,
                    $"Score '{entry.Score}' is invalid. Must be '10', '4.5', '4.3', '4.2', or '0'");
            }
        });
    }

    /// <summary>
    /// Final scores are placements: positive integers with no leading zeros.
    /// </summary>
    private static void ValidateFinalsScores(Round round, ValidationContext<Round> context)
    {
        ForEachScoringEntry(round, (path, entry) =>
        {
            if (string.IsNullOrEmpty(entry.Score)) return;

            if (!ValidationPatterns.FinalsScore().IsMatch(entry.Score))
            {
                AddFailure(context, path, ValidationErrorCodes.FinalsScoreInvalid,
                    $"Score '{entry.Score}' is invalid. Must be a positive integer (1 or greater)");
            }
        });
    }

    /// <summary>
    /// Visits every scoring entry in the round with its property path.
    /// </summary>
    private static void ForEachScoringEntry(Round round, Action<string, ScoringEntry> visit)
    {
        for (var competitorIndex = 0; competitorIndex < round.Competitors.Count; competitorIndex++)
        {
            var entries = round.Competitors[competitorIndex].ScoringEntries;
            if (entries == null) continue;

            for (var entryIndex = 0; entryIndex < entries.Count; entryIndex++)
            {
                visit($"Competitors[{competitorIndex}].ScoringEntries[{entryIndex}].Score", entries[entryIndex]);
            }
        }
    }

    #endregion

    #region Participant shape

    /// <summary>
    /// Preliminary competitors are individual dancers.
    /// </summary>
    private static void ValidateSingleParticipant(Round round, ValidationContext<Round> context)
    {
        for (var i = 0; i < round.Competitors.Count; i++)
        {
            var participants = round.Competitors[i].Participants;

            if (participants == null || participants.Count != 1)
            {
                AddFailure(context, $"Competitors[{i}].Participants",
                    ValidationErrorCodes.PrelimRequiresSingleParticipant,
                    "Preliminary round competitors must have exactly 1 participant");
            }
        }
    }

    /// <summary>
    /// Final competitors are a leader and a follower.
    /// </summary>
    private static void ValidateLeaderFollowerPairs(Round round, ValidationContext<Round> context)
    {
        for (var i = 0; i < round.Competitors.Count; i++)
        {
            var path = $"Competitors[{i}].Participants";
            var participants = round.Competitors[i].Participants;

            if (participants == null || participants.Count != 2)
            {
                AddFailure(context, path, ValidationErrorCodes.FinalsRequiresTwoParticipants,
                    "Final round competitors must have exactly 2 participants");
                continue;
            }

            if (!participants.Any(p => p.Type == ParticipantType.Leader))
            {
                AddFailure(context, path, ValidationErrorCodes.FinalsMissingLeader,
                    "Final round competitor must have one Leader");
            }

            if (!participants.Any(p => p.Type == ParticipantType.Follower))
            {
                AddFailure(context, path, ValidationErrorCodes.FinalsMissingFollower,
                    "Final round competitor must have one Follower");
            }
        }
    }

    #endregion

    #region Callbacks

    /// <summary>
    /// Preliminary competitors must carry a callback designation.
    /// </summary>
    private static void ValidateCallbackRequired(Round round, ValidationContext<Round> context)
    {
        for (var i = 0; i < round.Competitors.Count; i++)
        {
            if (string.IsNullOrEmpty(round.Competitors[i].Callback))
            {
                AddFailure(context, $"Competitors[{i}].Callback", ValidationErrorCodes.CallbackRequired,
                    "Callback is required for preliminary rounds");
            }
        }
    }

    /// <summary>
    /// Final competitors must not carry a callback designation.
    /// </summary>
    private static void ValidateCallbackNotAllowed(Round round, ValidationContext<Round> context)
    {
        for (var i = 0; i < round.Competitors.Count; i++)
        {
            if (!string.IsNullOrEmpty(round.Competitors[i].Callback))
            {
                AddFailure(context, $"Competitors[{i}].Callback", ValidationErrorCodes.CallbackNotAllowed,
                    "Callback must be empty for final rounds");
            }
        }
    }

    /// <summary>
    /// A preliminary round may designate at most three alternates in each role. Repeated
    /// alternate ranks are permitted: the Chief Judge may ask for two or more Alt 1s.
    /// </summary>
    private static void ValidateAlternateLimits(Round round, ValidationContext<Round> context)
    {
        foreach (var role in new[] { ParticipantType.Leader, ParticipantType.Follower })
        {
            var alternates = round.Competitors.Count(competitor =>
                RoleOf(competitor) == role
                && CallbackParser.TryParse(competitor.Callback, out var value)
                && value.Kind == CallbackKind.Alternate);

            if (alternates > ValidationConstants.MaxAlternatesPerRole)
            {
                AddFailure(context, "Competitors", ValidationErrorCodes.AlternatesTooMany,
                    $"A preliminary round may designate at most {ValidationConstants.MaxAlternatesPerRole} alternates per role, found {alternates} for {role}");
            }
        }
    }

    #endregion

    #region Ranks

    /// <summary>
    /// Preliminary rounds rank each role separately, so ranks repeat across roles by design.
    /// </summary>
    private static void ValidateRankUniquenessPerRole(Round round, ValidationContext<Round> context)
    {
        foreach (var role in new[] { ParticipantType.Leader, ParticipantType.Follower })
        {
            var duplicates = round.Competitors
                .Select((competitor, index) => (competitor, index))
                .Where(x => RoleOf(x.competitor) == role)
                .GroupBy(x => x.competitor.Rank)
                .Where(group => group.Count() > 1);

            foreach (var group in duplicates)
            {
                foreach (var (_, index) in group)
                {
                    AddFailure(context, $"Competitors[{index}].Rank", ValidationErrorCodes.CompetitorRankDuplicate,
                        $"Rank {group.Key} is used by more than one {role} in this round");
                }
            }
        }
    }

    /// <summary>
    /// Final rounds rank couples, so every rank in the round must be distinct.
    /// </summary>
    private static void ValidateRankUniqueness(Round round, ValidationContext<Round> context)
    {
        var duplicates = round.Competitors
            .Select((competitor, index) => (competitor, index))
            .GroupBy(x => x.competitor.Rank)
            .Where(group => group.Count() > 1);

        foreach (var group in duplicates)
        {
            foreach (var (_, index) in group)
            {
                AddFailure(context, $"Competitors[{index}].Rank", ValidationErrorCodes.CompetitorRankDuplicate,
                    $"Rank {group.Key} is used by more than one competitor in this round");
            }
        }
    }

    #endregion

    #region Judges

    /// <summary>
    /// Exactly one entry per competitor must supply the raw score, from either the Chief Judge
    /// or a Raw Score Judge.
    /// </summary>
    private static void ValidateRawScorerPerCompetitor(Round round, ValidationContext<Round> context)
    {
        for (var i = 0; i < round.Competitors.Count; i++)
        {
            var entries = round.Competitors[i].ScoringEntries;
            if (entries == null) continue;

            var rawScorers = entries.Count(e => IsRawScorer(e.JudgeType));

            if (rawScorers == 0)
            {
                AddFailure(context, $"Competitors[{i}].ScoringEntries", ValidationErrorCodes.ChiefJudgeMissing,
                    "Each competitor must have a score from the Chief Judge or a Raw Score Judge");
            }
            else if (rawScorers > 1)
            {
                AddFailure(context, $"Competitors[{i}].ScoringEntries", ValidationErrorCodes.ChiefJudgeMultiple,
                    $"Each competitor must have exactly one Chief Judge or Raw Score Judge score, found {rawScorers}");
            }
        }
    }

    /// <summary>
    /// The Chief Judge and a Raw Score Judge may not both raw score the same role.
    /// </summary>
    private static void ValidateRawScorerRoleExclusivity(Round round, ValidationContext<Round> context)
    {
        foreach (var role in new[] { ParticipantType.Leader, ParticipantType.Follower })
        {
            var typesForRole = round.Competitors
                .Where(competitor => RoleOf(competitor) == role)
                .SelectMany(competitor => competitor.ScoringEntries ?? [])
                .Where(entry => IsRawScorer(entry.JudgeType))
                .Select(entry => entry.JudgeType)
                .Distinct()
                .ToList();

            if (typesForRole.Count > 1)
            {
                AddFailure(context, "Competitors", ValidationErrorCodes.RawScoreJudgeRoleConflict,
                    $"The Chief Judge and Raw Score Judge may not both raw score the {role} role");
            }
        }
    }

    /// <summary>
    /// Whether the judge type supplies the raw score rather than sitting on the judging panel.
    /// </summary>
    private static bool IsRawScorer(JudgeType type)
    {
        return type is JudgeType.ChiefJudge or JudgeType.RawScoreJudge;
    }

    #endregion

    #region Duplicate names

    /// <summary>
    /// Flags competitors sharing a name who carry neither a WSDC ID nor a correlation ID, since
    /// nothing distinguishes them and the results cannot be attributed reliably.
    /// </summary>
    private static void ValidateAmbiguousDuplicateNames(Round round, ValidationContext<Round> context)
    {
        var byName = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        for (var competitorIndex = 0; competitorIndex < round.Competitors.Count; competitorIndex++)
        {
            var participants = round.Competitors[competitorIndex].Participants;
            if (participants == null) continue;

            for (var participantIndex = 0; participantIndex < participants.Count; participantIndex++)
            {
                var participant = participants[participantIndex];
                if (string.IsNullOrEmpty(participant.Name)) continue;

                var isIdentifiable = !string.IsNullOrEmpty(participant.WsdcId)
                                     || !string.IsNullOrEmpty(participant.CorrelationId);
                if (isIdentifiable) continue;

                if (!byName.TryGetValue(participant.Name, out var paths))
                {
                    paths = [];
                    byName[participant.Name] = paths;
                }

                paths.Add($"Competitors[{competitorIndex}].Participants[{participantIndex}].Name");
            }
        }

        foreach (var (name, paths) in byName.Where(entry => entry.Value.Count > 1))
        {
            foreach (var path in paths)
            {
                AddFailure(context, path, ValidationErrorCodes.ParticipantAmbiguousDuplicateName,
                    $"'{name}' appears {paths.Count} times in this round with no WSDC ID or correlation ID to tell the competitors apart. " +
                    "Add a WSDC ID, add a distinct correlation ID, or correct the duplicated name.");
            }
        }
    }

    #endregion

    /// <summary>
    /// The role a competitor entry is dancing, for preliminary rounds where an entry is one
    /// dancer. Returns null when the entry is not a single-role entry.
    /// </summary>
    private static ParticipantType? RoleOf(Competitor competitor)
    {
        if (competitor.Participants is not { Count: 1 })
        {
            return null;
        }

        return competitor.Participants[0].Type;
    }
}
