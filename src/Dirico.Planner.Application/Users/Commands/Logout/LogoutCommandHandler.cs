using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Exceptions;
using Dirico.Planner.Domain.Repositories;

namespace Dirico.Planner.Application.Users.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : IRequest<bool>;

public sealed class LogoutCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<LogoutCommand, bool>
{
    public async Task<bool> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);

        if (refreshToken is null)
        {
            throw new NotFoundException("Refresh token was not found.");
        }

        if (!refreshToken.IsActive)
        {
            throw new UnauthorizedException("Refresh token is no longer active.");
        }

        await refreshTokenRepository.RevokeAsync(refreshToken, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
