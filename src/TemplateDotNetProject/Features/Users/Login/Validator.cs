using FluentValidation;

namespace TemplateDotNetProject.Features.Users.Login;

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Login.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Login.Password).NotEmpty();
    }
}
