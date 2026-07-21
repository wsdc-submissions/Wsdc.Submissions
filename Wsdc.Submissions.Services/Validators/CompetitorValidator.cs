using FluentValidation;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Services.Validators.Constants;
using Wsdc.Submissions.Services.Validators.Helpers;

namespace Wsdc.Submissions.Services.Validators;

/// <summary>
/// Validator for Competitor DTO.
/// </summary>
/// <remarks>
/// Rules that depend on the round type (how many participants an entry carries, which callback
/// values are permitted, and how scores are shaped) live in <see cref="RoundValidator"/>.
/// </remarks>
public class CompetitorValidator : AbstractValidator<Competitor>
{
    public CompetitorValidator()
    {
        // PARTICIPANTS
        RuleFor(x => x.Participants)
            .NotNull()
            .WithMessage("Participants list is required")
            .WithErrorCode(ValidationErrorCodes.ParticipantsRequired);

        When(x => x.Participants != null, () =>
        {
            RuleFor(x => x.Participants)
                .Must(participants => participants.Count >= ValidationConstants.MinParticipants)
                .WithMessage("Competitor must have at least one participant")
                .WithErrorCode(ValidationErrorCodes.ParticipantsTooFew);

            RuleFor(x => x.Participants)
                .Must(participants => participants.Count <= ValidationConstants.MaxParticipants)
                .WithMessage($"Competitor must have no more than {ValidationConstants.MaxParticipants} participants")
                .WithErrorCode(ValidationErrorCodes.ParticipantsTooMany);

            RuleFor(x => x.Participants)
                .Must(HaveUniqueParticipantIds)
                .WithMessage("Competitor cannot have duplicate participant WSDC IDs")
                .WithErrorCode(ValidationErrorCodes.ParticipantDuplicateId);

            RuleForEach(x => x.Participants)
                .SetValidator(new ParticipantValidator());
        });

        // CALLBACK (presence is a round-type rule; format is checked whenever a value is given)
        When(x => !string.IsNullOrEmpty(x.Callback), () =>
        {
            RuleFor(x => x.Callback)
                .MaximumLength(ValidationConstants.MaxCallbackLength)
                .WithMessage($"Callback must not exceed {ValidationConstants.MaxCallbackLength} characters")
                .WithErrorCode(ValidationErrorCodes.CallbackInvalid);

            RuleFor(x => x.Callback)
                .Must(callback => CallbackParser.TryParse(callback, out _))
                .WithMessage("Callback must be one of: p, P, PROMOTED, y, Y, yes, YES, n, N, no, NO, A1, A2, A3")
                .WithErrorCode(ValidationErrorCodes.CallbackInvalid);
        });

        // RANK
        RuleFor(x => x.Rank)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Rank must be a positive integer of 1 or greater")
            .WithErrorCode(ValidationErrorCodes.CompetitorRankInvalid);

        // SCORING ENTRIES
        RuleFor(x => x.ScoringEntries)
            .NotNull()
            .WithMessage("Scoring entries list is required")
            .WithErrorCode(ValidationErrorCodes.ScoringEntriesRequired);

        When(x => x.ScoringEntries != null, () =>
        {
            RuleFor(x => x.ScoringEntries)
                .Must(entries => entries.Count >= ValidationConstants.MinScoringEntries)
                .WithMessage($"Competitor must have at least {ValidationConstants.MinScoringEntries} scoring entries")
                .WithErrorCode(ValidationErrorCodes.ScoringEntriesTooFew);

            RuleFor(x => x.ScoringEntries)
                .Must(entries => entries.Count <= ValidationConstants.MaxScoringEntries)
                .WithMessage($"Competitor must have no more than {ValidationConstants.MaxScoringEntries} scoring entries")
                .WithErrorCode(ValidationErrorCodes.ScoringEntriesTooMany);

            RuleFor(x => x.ScoringEntries)
                .Must(HaveUniqueJudgeIds)
                .WithMessage("Competitor cannot have duplicate judge WSDC IDs")
                .WithErrorCode(ValidationErrorCodes.JudgeDuplicateId);

            RuleForEach(x => x.ScoringEntries)
                .SetValidator(new ScoringEntryValidator());
        });
    }

    /// <summary>
    /// Validates that there are no duplicate participant WSDC IDs. Blank IDs are excluded:
    /// competitors without a WSDC ID are expected and must not collide with one another.
    /// </summary>
    private static bool HaveUniqueParticipantIds(List<Participant> participants)
    {
        var ids = participants
            .Where(p => !string.IsNullOrEmpty(p.WsdcId))
            .Select(p => p.WsdcId)
            .ToList();

        return ids.Count == ids.Distinct().Count();
    }

    /// <summary>
    /// Validates that there are no duplicate judge WSDC IDs. Blank IDs are excluded, since
    /// judges without a WSDC ID are expected and must not collide with one another.
    /// </summary>
    private static bool HaveUniqueJudgeIds(List<ScoringEntry> scoringEntries)
    {
        var ids = scoringEntries
            .Where(e => !string.IsNullOrEmpty(e.JudgeWsdcId))
            .Select(e => e.JudgeWsdcId)
            .ToList();

        return ids.Count == ids.Distinct().Count();
    }
}
