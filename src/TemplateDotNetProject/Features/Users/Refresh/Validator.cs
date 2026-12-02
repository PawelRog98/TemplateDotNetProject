using FluentValidation;

namespace TemplateDotNetProject.Features.Users.Refresh;

public class Validator : AbstractValidator<Command>
{
    public Validator()
    {
        RuleFor(x => x.Refresh.RefreshToken).NotEmpty();
    }
}
