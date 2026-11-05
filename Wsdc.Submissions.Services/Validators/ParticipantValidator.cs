using FluentValidation;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.Services.Validators;

/// <summary>
/// Validator for Participant DTO
/// </summary>
/// <remarks>
/// Whether a WSDC ID is <em>required</em> depends on the division the participant is competing
/// in, so that rule lives in <see cref="DivisionValidator"/> where the division type is known.
/// </remarks>
public class ParticipantValidator : AbstractValidator<Participant>
{
    public ParticipantValidator()
    {
        // WSDC ID (optional here; see remarks)
        When(x => !string.IsNullOrEmpty(x.WsdcId), () =>
        {
            RuleFor(x => x.WsdcId)
                .Must(id => ValidationPatterns.WsdcId().IsMatch(id))
                .WithMessage($"Participant WSDC ID must be 1 to {ValidationConstants.MaxWsdcIdLength} digits")
                .WithErrorCode(ValidationErrorCodes.ParticipantIdInvalidFormat);
        });

        // TYPE
        RuleFor(x => x.Type)
            .Must(type => Enum.IsDefined(type) && type != ParticipantType.Undefined)
            .WithMessage("Participant type must be 'Leader' or 'Follower'")
            .WithErrorCode(ValidationErrorCodes.ParticipantTypeInvalid);

        // NAME
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Participant name is required")
            .WithErrorCode(ValidationErrorCodes.ParticipantNameRequired);

        RuleFor(x => x.Name)
            .MaximumLength(ValidationConstants.MaxPersonNameLength)
            .WithMessage($"Participant name must not exceed {ValidationConstants.MaxPersonNameLength} characters")
            .WithErrorCode(ValidationErrorCodes.ParticipantNameTooLong);

        When(x => !string.IsNullOrEmpty(x.Name), () =>
        {
            RuleFor(x => x.Name)
                .Must(name => ValidationPatterns.PersonName().IsMatch(name))
                .WithMessage("Participant name may contain only letters, spaces, periods, apostrophes and hyphens")
                .WithErrorCode(ValidationErrorCodes.ParticipantNameInvalidCharacters);
        });

        // CORRELATION ID (optional)
        RuleFor(x => x.CorrelationId)
            .MaximumLength(ValidationConstants.MaxCorrelationIdLength)
            .WithMessage($"Participant correlation ID must not exceed {ValidationConstants.MaxCorrelationIdLength} characters")
            .WithErrorCode(ValidationErrorCodes.ParticipantCorrelationIdTooLong);

        When(x => !string.IsNullOrEmpty(x.CorrelationId), () =>
        {
            RuleFor(x => x.CorrelationId)
                .Must(id => ValidationPatterns.CorrelationId().IsMatch(id!))
                .WithMessage("Participant correlation ID contains unsupported characters")
                .WithErrorCode(ValidationErrorCodes.ParticipantCorrelationIdInvalidCharacters);
        });
    }
}
