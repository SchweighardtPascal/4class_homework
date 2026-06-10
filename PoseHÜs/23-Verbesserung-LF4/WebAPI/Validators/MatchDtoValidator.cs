namespace WebAPI.Validators;

using Core.QueryResult;

using FluentValidation;

public class MatchDtoValidator : AbstractValidator<MatchResultDto>
{
    public MatchDtoValidator()
    {
        RuleFor(x => x.PlayerA)
            .MaximumLength(200)
            .WithMessage("PlayerA must not exceed 200 characters.");

        RuleFor(x => x.PlayerA)
            .MaximumLength(200)
            .WithMessage("PlayerB must not exceed 200 characters.");

        RuleFor(x => x.Tournament)
            .MaximumLength(200)
            .WithMessage("Tournament must not exceed 200 characters.");

        RuleFor(x => x.Remark)
            .MaximumLength(200)
            .WithMessage("Remark must not exceed 200 characters.")
            .When(x => x.Remark is not null);
    }
}