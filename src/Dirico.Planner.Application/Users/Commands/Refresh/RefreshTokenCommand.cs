using Dirico.Planner.Application.Abstractions;
using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Results;
using Dirico.Planner.Application.Users.DTOs;
using Dirico.Planner.Domain.Repositories;

namespace Dirico.Planner.Application.Users.Commands.Refresh;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<Result<LoginResponseDto>>;

public sealed class RefreshTokenCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IJwtTokenGenerator jwtTokenGenerator,
    IDateTimeProvider dateTimeProvider,
    ITokenSettings tokenSettings,
    IUnitOfWork unitOfWork) : IRequestHandler<RefreshTokenCommand, Result<LoginResponseDto>>
{
    public async Task<Result<LoginResponseDto>> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        var refreshToken = await refreshTokenRepository.GetByTokenWithUserAsync(
            request.RefreshToken,
            cancellationToken);

        if (refreshToken is null)
        {
            return Result.Failure<LoginResponseDto>(
                ResultCodes.Unauthorized,
                "Refresh token is invalid.");
        }

        if (!refreshToken.IsActive)
        {
            return Result.Failure<LoginResponseDto>(
                ResultCodes.Unauthorized,
                "Refresh token is no longer active.");
        }

        await refreshTokenRepository.RevokeAsync(refreshToken, cancellationToken);
        var (accessToken, expiresAt) = jwtTokenGenerator.GenerateAccessToken(refreshToken.User);
        var newRefreshTokenValue = jwtTokenGenerator.GenerateRefreshToken();
        var newRefreshToken = Domain.Users.RefreshToken.Create(
            refreshToken.UserId,
            newRefreshTokenValue,
            dateTimeProvider.UtcNow.AddDays(tokenSettings.RefreshTokenExpirationDays));

        await refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshTokenValue,
            ExpiresAt = expiresAt
        });
    }
}
