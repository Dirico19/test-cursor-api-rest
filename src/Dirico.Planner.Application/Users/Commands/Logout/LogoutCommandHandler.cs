using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Results;
using Dirico.Planner.Domain.Repositories;

namespace Dirico.Planner.Application.Users.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : IRequest<Result<bool>>;

public sealed class LogoutCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<LogoutCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = await refreshTokenRepository.GetByTokenAsync(request.RefreshToken, cancellationToken);

        if (refreshToken is null)
        {
            return Result.Failure<bool>(ResultCodes.NotFound, "Refresh token was not found.");
        }

        if (!refreshToken.IsActive)
        {
            return Result.Failure<bool>(ResultCodes.Unauthorized, "Refresh token is no longer active.");
        }

        await refreshTokenRepository.RevokeAsync(refreshToken, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(true);
    }
}
