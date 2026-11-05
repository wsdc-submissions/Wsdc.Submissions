using FluentValidation;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;

namespace Wsdc.Submissions.Services.Validators;

/// <summary>
/// Validator for Staff DTO
/// </summary>
public class StaffValidator : AbstractValidator<Staff>
{
    public StaffValidator()
    {
        // WSDC ID (optional)
        When(x => !string.IsNullOrEmpty(x.WsdcId), () =>
        {
            RuleFor(x => x.WsdcId)
                .Must(id => ValidationPatterns.WsdcId().IsMatch(id))
                .WithMessage($"Staff WSDC ID must be 1 to {ValidationConstants.MaxWsdcIdLength} digits")
                .WithErrorCode(ValidationErrorCodes.StaffIdInvalidFormat);
        });

        // TYPE
        RuleFor(x => x.Type)
            .Must(type => Enum.IsDefined(type) && type != StaffType.Undefined)
            .WithMessage(ValidationConstants.InvalidStaffTypeMessage)
            .WithErrorCode(ValidationErrorCodes.StaffTypeInvalid);

        // NAME
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Staff name is required")
            .WithErrorCode(ValidationErrorCodes.StaffNameRequired);

        RuleFor(x => x.Name)
            .MaximumLength(ValidationConstants.MaxPersonNameLength)
            .WithMessage($"Staff name must not exceed {ValidationConstants.MaxPersonNameLength} characters")
            .WithErrorCode(ValidationErrorCodes.StaffNameTooLong);

        When(x => !string.IsNullOrEmpty(x.Name), () =>
        {
            RuleFor(x => x.Name)
                .Must(name => ValidationPatterns.GeneralText().IsMatch(name))
                .WithMessage("Staff name contains unsupported characters")
                .WithErrorCode(ValidationErrorCodes.StaffNameInvalidCharacters);
        });

        // EMAIL (optional)
        RuleFor(x => x.Email)
            .MaximumLength(ValidationConstants.MaxEmailLength)
            .WithMessage($"Staff email must not exceed {ValidationConstants.MaxEmailLength} characters")
            .WithErrorCode(ValidationErrorCodes.StaffEmailTooLong);

        When(x => !string.IsNullOrEmpty(x.Email), () =>
        {
            RuleFor(x => x.Email)
                .EmailAddress()
                .WithMessage("Staff email is not a valid email address")
                .WithErrorCode(ValidationErrorCodes.StaffEmailInvalid);
        });

        // PHONE (optional)
        When(x => !string.IsNullOrEmpty(x.Phone), () =>
        {
            RuleFor(x => x.Phone)
                .Must(phone => ValidationPatterns.Phone().IsMatch(phone))
                .WithMessage("Staff phone must be 7 to 20 digits, optionally prefixed with '+'")
                .WithErrorCode(ValidationErrorCodes.StaffPhoneInvalid);
        });

        // CORRELATION ID (optional)
        RuleFor(x => x.CorrelationId)
            .MaximumLength(ValidationConstants.MaxCorrelationIdLength)
            .WithMessage($"Staff correlation ID must not exceed {ValidationConstants.MaxCorrelationIdLength} characters")
            .WithErrorCode(ValidationErrorCodes.StaffCorrelationIdTooLong);

        When(x => !string.IsNullOrEmpty(x.CorrelationId), () =>
        {
            RuleFor(x => x.CorrelationId)
                .Must(id => ValidationPatterns.CorrelationId().IsMatch(id!))
                .WithMessage("Staff correlation ID contains unsupported characters")
                .WithErrorCode(ValidationErrorCodes.StaffCorrelationIdInvalidCharacters);
        });
    }
}
