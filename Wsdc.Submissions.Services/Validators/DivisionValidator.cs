using FluentValidation;
using FluentValidation.Results;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;
using Wsdc.Submissions.Services.Validators.Helpers;

namespace Wsdc.Submissions.Services.Validators;

/// <summary>
/// Validator for Division DTO.
/// </summary>
/// <remarks>
/// The division owns the rules that need to know its skill level, most notably whether
/// competitors must supply a WSDC ID.
/// </remarks>
public class DivisionValidator : AbstractValidator<Division>
{
    /// <summary>
    /// Divisions in which every competitor must have a WSDC ID. Age-based divisions
    /// (Juniors, Masters, Sophisticated) and the levels below Intermediate are exempt.
    /// </summary>
    private static readonly HashSet<DivisionType> DivisionsRequiringWsdcId =
    [
        DivisionType.Intermediate,
        DivisionType.Advanced,
        DivisionType.AllStar,
        DivisionType.Champions
    ];

    public DivisionValidator()
    {
        // DIVISION TYPE
        RuleFor(x => x.Type)
            .Must(type => Enum.IsDefined(type) && type != DivisionType.Undefined)
            .WithMessage("Division type must be one of: Newcomer, Novice, Intermediate, Advanced, AllStar, Champions, Masters, Juniors, Sophisticated")
            .WithErrorCode(ValidationErrorCodes.DivisionTypeInvalid);

        // ROUNDS
        RuleFor(x => x.Rounds)
            .NotNull()
            .WithMessage("Rounds list is required")
            .WithErrorCode(ValidationErrorCodes.RoundsRequired);

        When(x => x.Rounds != null, () =>
        {
            RuleFor(x => x.Rounds)
                .Must(rounds => rounds.Count >= ValidationConstants.MinRounds)
                .WithMessage($"Division must have at least {ValidationConstants.MinRounds} round")
                .WithErrorCode(ValidationErrorCodes.RoundsTooFew);

            RuleFor(x => x.Rounds)
                .Must(rounds => rounds.Count <= ValidationConstants.MaxRounds)
                .WithMessage($"Division must have no more than {ValidationConstants.MaxRounds} rounds")
                .WithErrorCode(ValidationErrorCodes.RoundsTooMany);

            RuleFor(x => x.Rounds)
                .Must(rounds => rounds.Select(r => r.Type).Distinct().Count() == rounds.Count)
                .WithMessage("Division may not contain the same round type more than once")
                .WithErrorCode(ValidationErrorCodes.RoundsDuplicateType);

            // Round types are ordered Prelims, Quarters, Semis, Finals by enum value.
            RuleFor(x => x.Rounds)
                .Must(BeInCompetitionOrder)
                .WithMessage("Rounds must be ordered Prelims, Quarters, Semis, Finals")
                .WithErrorCode(ValidationErrorCodes.RoundsOutOfOrder);

            // Chart 6 requires a final round at every tier.
            RuleFor(x => x.Rounds)
                .Must(rounds => rounds.Any(r => r.Type == RoundType.Finals))
                .WithMessage("Division must include a Finals round")
                .WithErrorCode(ValidationErrorCodes.RoundsMissingFinals);

            RuleForEach(x => x.Rounds)
                .SetValidator(new RoundValidator());

            // Skill-level divisions from Intermediate upward require a WSDC ID per competitor.
            RuleFor(x => x)
                .Custom(ValidateWsdcIdsRequiredForDivision);

            // Chart 6 round structure. Flagged for follow-up but never blocking.
            RuleFor(x => x)
                .Custom(ValidateTierRoundStructure);
        });
    }

    /// <summary>
    /// Validates that rounds appear in ascending competition order.
    /// </summary>
    private static bool BeInCompetitionOrder(List<Round> rounds)
    {
        for (var i = 1; i < rounds.Count; i++)
        {
            if (rounds[i].Type <= rounds[i - 1].Type)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Checks the division's rounds against the round structure Chart 6 prescribes for its tier.
    /// </summary>
    /// <remarks>
    /// These are reported as warnings: the rules require tier violations to be flagged for WSDC
    /// follow-up, but they must not prevent the results being submitted.
    /// </remarks>
    private static void ValidateTierRoundStructure(Division division, ValidationContext<Division> context)
    {
        var profile = TierCalculator.Profile(division);

        // Too small to be tiered at all; the minimum-competitor rules already cover this.
        if (Math.Max(profile.LeaderCount, profile.FollowerCount) < TierCalculator.MinimumTieredRoleCount)
        {
            return;
        }

        var rolesAreUneven = profile.LeaderCount != profile.FollowerCount;
        var heldRounds = division.Rounds.Select(r => r.Type).ToHashSet();

        foreach (var roundType in new[] { RoundType.Prelims, RoundType.Quarters, RoundType.Semis })
        {
            var requirement = TierCalculator.RequirementFor(profile.Tier, roundType, rolesAreUneven);
            var wasHeld = heldRounds.Contains(roundType);

            if (requirement == RoundRequirement.Required && !wasHeld)
            {
                // The 10% allowance lets a division that only just reached its tier drop a round.
                if (profile.MayWaiveARound)
                {
                    continue;
                }

                AddWarning(context, "Rounds", ValidationErrorCodes.TierRoundRequired,
                    $"A Tier {profile.Tier} division ({profile.LeaderCount} leaders, {profile.FollowerCount} followers) must hold a {roundType} round");
            }
            else if (requirement == RoundRequirement.Prohibited && wasHeld)
            {
                AddWarning(context, "Rounds", ValidationErrorCodes.TierRoundProhibited,
                    $"A Tier {profile.Tier} division ({profile.LeaderCount} leaders, {profile.FollowerCount} followers) should not hold a {roundType} round");
            }
        }
    }

    /// <summary>
    /// Adds a non-blocking finding.
    /// </summary>
    private static void AddWarning(
        ValidationContext<Division> context,
        string propertyPath,
        string errorCode,
        string message)
    {
        context.AddFailure(new ValidationFailure(propertyPath, message)
        {
            ErrorCode = errorCode,
            Severity = Severity.Warning
        });
    }

    /// <summary>
    /// Flags participants missing a WSDC ID in divisions that require one.
    /// </summary>
    private static void ValidateWsdcIdsRequiredForDivision(Division division, ValidationContext<Division> context)
    {
        if (!DivisionsRequiringWsdcId.Contains(division.Type))
        {
            return;
        }

        for (var roundIndex = 0; roundIndex < division.Rounds.Count; roundIndex++)
        {
            var competitors = division.Rounds[roundIndex].Competitors;
            if (competitors == null) continue;

            for (var competitorIndex = 0; competitorIndex < competitors.Count; competitorIndex++)
            {
                var participants = competitors[competitorIndex].Participants;
                if (participants == null) continue;

                for (var participantIndex = 0; participantIndex < participants.Count; participantIndex++)
                {
                    if (!string.IsNullOrEmpty(participants[participantIndex].WsdcId))
                    {
                        continue;
                    }

                    var path = $"Rounds[{roundIndex}].Competitors[{competitorIndex}].Participants[{participantIndex}].WsdcId";

                    context.AddFailure(new ValidationFailure(
                        path,
                        $"A WSDC ID is required for every competitor in the {division.Type} division")
                    {
                        ErrorCode = ValidationErrorCodes.ParticipantIdRequiredForDivision
                    });
                }
            }
        }
    }
}
