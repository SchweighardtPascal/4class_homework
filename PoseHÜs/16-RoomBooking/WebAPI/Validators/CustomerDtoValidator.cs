namespace WebAPI.Validators;

using FluentValidation;

using WebAPI.Endpoints;

public class CustomerDtoValidator : AbstractValidator<CustomerDto>
{
    public CustomerDtoValidator()
    {
        RuleFor(x => x.LastName)
            .MinimumLength(3)
            .WithMessage("LastName must be at least 3 characters long");

        RuleFor(x => x.Email)
            .EmailAddress()
            .WithMessage("Email must be valid");
    }
}