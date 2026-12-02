using FluentValidation;

namespace TemplateDotNetProject.Features.Users.Register;

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Register.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Register.Password)
            .NotEmpty()
            .MinimumLength(12)
            .MaximumLength(128);

        RuleFor(x => x.Register.ConfirmPassword)
            .Equal(x => x.Register.Password)
            .WithMessage("Passwords do not match.");

        RuleFor(x => x.Register.PublicNick)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(100);

        RuleFor(x => x.Register.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Register.LastName).NotEmpty().MaximumLength(100);
    }
}
