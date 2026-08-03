using Dirico.Planner.Application.Users.Commands.Logout;
using FluentValidation;

namespace Dirico.Planner.Application.Users.Commands.Logout;

public sealed class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(command => command.RefreshToken)
            .NotEmpty();
    }
}
