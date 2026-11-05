using FluentValidation;
using Wsdc.Submissions.Models.Dtos;
using Wsdc.Submissions.Models.Enums;
using Wsdc.Submissions.Services.Validators.Constants;
using Wsdc.Submissions.Services.Validators.Helpers;

namespace Wsdc.Submissions.Services.Validators;

/// <summary>
/// Validator for Event DTO with custom business rules
/// </summary>
public class EventValidator : AbstractValidator<Event>
{
    public EventValidator()
    {
        // EVENT KEY
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Event ID is required")
            .WithErrorCode(ValidationErrorCodes.EventIdRequired);

        When(x => !string.IsNullOrEmpty(x.Id), () =>
        {
            RuleFor(x => x.Id)
                .Must(id => ValidationPatterns.EventKey().IsMatch(id))
                .WithMessage("Event ID must be a WSDC-issued UUID followed by '_' and the submission year and month, e.g. '3f2504e0-4f89-11d3-9a0c-0305e82c3301_202605'")
                .WithErrorCode(ValidationErrorCodes.EventIdInvalidFormat);
        });

        // EVENT NAME
        RuleFor(x => x.EventName)
            .NotEmpty()
            .WithMessage("Event name is required")
            .WithErrorCode(ValidationErrorCodes.EventNameRequired);

        RuleFor(x => x.EventName)
            .MaximumLength(ValidationConstants.MaxEventNameLength)
            .WithMessage($"Event name must not exceed {ValidationConstants.MaxEventNameLength} characters")
            .WithErrorCode(ValidationErrorCodes.EventNameTooLong);

        When(x => !string.IsNullOrEmpty(x.EventName), () =>
        {
            RuleFor(x => x.EventName)
                .Must(name => ValidationPatterns.GeneralText().IsMatch(name))
                .WithMessage("Event name contains unsupported characters")
                .WithErrorCode(ValidationErrorCodes.EventNameInvalidCharacters);
        });

        // EVENT DATES
        RuleFor(x => x.EventStartDate)
            .NotEmpty()
            .WithMessage("Event start date is required")
            .WithErrorCode(ValidationErrorCodes.EventStartDateRequired);

        RuleFor(x => x.EventEndDate)
            .NotEmpty()
            .WithMessage("Event end date is required")
            .WithErrorCode(ValidationErrorCodes.EventEndDateRequired);

        // Compared as calendar dates: the rules treat these as ISO dates, so a time component
        // must not make an end date on the same day look earlier than the start.
        RuleFor(x => x.EventEndDate)
            .Must((@event, endDate) => endDate.Date >= @event.EventStartDate.Date)
            .WithMessage("Event end date must be on or after the start date")
            .WithErrorCode(ValidationErrorCodes.EventInvalidDateRange);

        AddVenueRules();
        AddStaffRules();
        AddDivisionRules();
    }

    /// <summary>
    /// Venue name, address, locality and country rules.
    /// </summary>
    private void AddVenueRules()
    {
        RuleFor(x => x.VenueName)
            .NotEmpty()
            .WithMessage("Venue name is required")
            .WithErrorCode(ValidationErrorCodes.VenueNameRequired);

        RuleFor(x => x.VenueName)
            .MaximumLength(ValidationConstants.MaxVenueTextLength)
            .WithMessage($"Venue name must not exceed {ValidationConstants.MaxVenueTextLength} characters")
            .WithErrorCode(ValidationErrorCodes.VenueNameTooLong);

        RuleFor(x => x.VenueAddress1)
            .NotEmpty()
            .WithMessage("Venue address line 1 is required")
            .WithErrorCode(ValidationErrorCodes.VenueAddress1Required);

        RuleFor(x => x.VenueAddress1)
            .MaximumLength(ValidationConstants.MaxVenueTextLength)
            .WithMessage($"Venue address line 1 must not exceed {ValidationConstants.MaxVenueTextLength} characters")
            .WithErrorCode(ValidationErrorCodes.VenueAddress1TooLong);

        RuleFor(x => x.VenueAddress2)
            .MaximumLength(ValidationConstants.MaxVenueTextLength)
            .WithMessage($"Venue address line 2 must not exceed {ValidationConstants.MaxVenueTextLength} characters")
            .WithErrorCode(ValidationErrorCodes.VenueAddress2TooLong);

        RuleFor(x => x.VenueCity)
            .NotEmpty()
            .WithMessage("Venue city is required")
            .WithErrorCode(ValidationErrorCodes.VenueCityRequired);

        RuleFor(x => x.VenueCity)
            .MaximumLength(ValidationConstants.MaxVenueLocalityLength)
            .WithMessage($"Venue city must not exceed {ValidationConstants.MaxVenueLocalityLength} characters")
            .WithErrorCode(ValidationErrorCodes.VenueCityTooLong);

        RuleFor(x => x.VenueStateOrProvince)
            .MaximumLength(ValidationConstants.MaxVenueLocalityLength)
            .WithMessage($"Venue state or province must not exceed {ValidationConstants.MaxVenueLocalityLength} characters")
            .WithErrorCode(ValidationErrorCodes.VenueStateOrProvinceTooLong);

        RuleFor(x => x.VenuePostalCode)
            .NotEmpty()
            .WithMessage("Venue postal code is required")
            .WithErrorCode(ValidationErrorCodes.VenuePostalCodeRequired);

        RuleFor(x => x.VenuePostalCode)
            .MaximumLength(ValidationConstants.MaxVenueLocalityLength)
            .WithMessage($"Venue postal code must not exceed {ValidationConstants.MaxVenueLocalityLength} characters")
            .WithErrorCode(ValidationErrorCodes.VenuePostalCodeTooLong);

        // Character-class checks, applied only when a value is present so that a missing
        // required field reports "required" rather than doubling up with a format error.
        AddTextCharacterRule(x => x.VenueName, "Venue name", ValidationErrorCodes.VenueNameInvalidCharacters);
        AddTextCharacterRule(x => x.VenueAddress1, "Venue address line 1", ValidationErrorCodes.VenueAddress1InvalidCharacters);
        AddTextCharacterRule(x => x.VenueAddress2, "Venue address line 2", ValidationErrorCodes.VenueAddress2InvalidCharacters);
        AddTextCharacterRule(x => x.VenueCity, "Venue city", ValidationErrorCodes.VenueCityInvalidCharacters);
        AddTextCharacterRule(x => x.VenueStateOrProvince, "Venue state or province", ValidationErrorCodes.VenueStateOrProvinceInvalidCharacters);
        AddTextCharacterRule(x => x.VenuePostalCode, "Venue postal code", ValidationErrorCodes.VenuePostalCodeInvalidCharacters);

        RuleFor(x => x.VenueCountry)
            .NotEmpty()
            .WithMessage("Venue country is required")
            .WithErrorCode(ValidationErrorCodes.VenueCountryRequired);

        When(x => !string.IsNullOrEmpty(x.VenueCountry), () =>
        {
            RuleFor(x => x.VenueCountry)
                .Must(code => ValidationPatterns.CountryCode().IsMatch(code) && CountryCodes.IsValid(code))
                .WithMessage("Venue country must be a valid ISO 3166-1 alpha-2 country code")
                .WithErrorCode(ValidationErrorCodes.VenueCountryInvalid);
        });
    }

    /// <summary>
    /// Applies the general text character class to a field, only when that field has a value.
    /// </summary>
    private void AddTextCharacterRule(
        System.Linq.Expressions.Expression<Func<Event, string>> selector,
        string fieldLabel,
        string errorCode)
    {
        var compiled = selector.Compile();

        When(x => !string.IsNullOrEmpty(compiled(x)), () =>
        {
            RuleFor(selector)
                .Must(value => ValidationPatterns.GeneralText().IsMatch(value))
                .WithMessage($"{fieldLabel} contains unsupported characters")
                .WithErrorCode(errorCode);
        });
    }

    /// <summary>
    /// Staff count and required-role rules.
    /// </summary>
    private void AddStaffRules()
    {
        RuleFor(x => x.Staff)
            .NotNull()
            .WithMessage("Staff list is required")
            .WithErrorCode(ValidationErrorCodes.StaffRequired);

        When(x => x.Staff != null, () =>
        {
            // Requiring one of each role also enforces the minimum of three staff: three
            // distinct roles cannot be filled by fewer than three people. A bare count check
            // would additionally pass for three staff holding none of the required roles.
            AddRequiredStaffRoleRule(StaffType.Director, ValidationErrorCodes.StaffMissingDirector);
            AddRequiredStaffRoleRule(StaffType.ChiefJudge, ValidationErrorCodes.StaffMissingChiefJudge);
            AddRequiredStaffRoleRule(StaffType.Scorer, ValidationErrorCodes.StaffMissingScorer);

            RuleForEach(x => x.Staff)
                .SetValidator(new StaffValidator());
        });
    }

    /// <summary>
    /// Requires at least one staff member holding the supplied role.
    /// </summary>
    private void AddRequiredStaffRoleRule(StaffType requiredType, string errorCode)
    {
        RuleFor(x => x.Staff)
            .Must(staff => staff.Any(member => member.Type == requiredType))
            .WithMessage($"Event must have at least one {requiredType}")
            .WithErrorCode(errorCode);
    }

    /// <summary>
    /// Registry and non-registry division rules.
    /// </summary>
    private void AddDivisionRules()
    {
        RuleFor(x => x.DivisionsRegistry)
            .NotNull()
            .WithMessage("Registry divisions list is required")
            .WithErrorCode(ValidationErrorCodes.DivisionsRequired);

        When(x => x.DivisionsRegistry != null, () =>
        {
            RuleFor(x => x.DivisionsRegistry)
                .Must(divisions => divisions.Count >= ValidationConstants.MinDivisions)
                .WithMessage($"Event must have at least {ValidationConstants.MinDivisions} registry divisions")
                .WithErrorCode(ValidationErrorCodes.DivisionsTooFew);

            RuleFor(x => x.DivisionsRegistry)
                .Must(divisions => divisions.Count <= ValidationConstants.MaxDivisions)
                .WithMessage($"Event must have no more than {ValidationConstants.MaxDivisions} registry divisions")
                .WithErrorCode(ValidationErrorCodes.DivisionsTooMany);

            // A registry event may hold only one Jack and Jill per skill level or age contest.
            RuleFor(x => x.DivisionsRegistry)
                .Must(divisions => divisions.Select(d => d.Type).Distinct().Count() == divisions.Count)
                .WithMessage("Event may not submit the same registry division more than once")
                .WithErrorCode(ValidationErrorCodes.DivisionsDuplicateType);

            RuleForEach(x => x.DivisionsRegistry)
                .SetValidator(new DivisionValidator());
        });

        RuleForEach(x => x.DivisionsNonRegistry)
            .MaximumLength(ValidationConstants.MaxDivisionLabelLength)
            .WithMessage($"Non-registry division name must not exceed {ValidationConstants.MaxDivisionLabelLength} characters")
            .WithErrorCode(ValidationErrorCodes.DivisionLabelTooLong);

        RuleForEach(x => x.DivisionsNonRegistry)
            .Must(label => !string.IsNullOrEmpty(label) && ValidationPatterns.DivisionLabel().IsMatch(label))
            .WithMessage("Non-registry division name contains unsupported characters")
            .WithErrorCode(ValidationErrorCodes.DivisionLabelInvalidCharacters);
    }
}
