using Dirico.Planner.Application.Abstractions;
using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Results;
using Dirico.Planner.Application.Users.DTOs;
using Dirico.Planner.Domain.Repositories;
using Dirico.Planner.Domain.Users;

namespace Dirico.Planner.Application.Users.Commands.Login;

public sealed record LoginCommand(string Username, string Password) : IRequest<Result<LoginResponseDto>>;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator,
    IDateTimeProvider dateTimeProvider,
    ITokenSettings tokenSettings,
    IUnitOfWork unitOfWork) : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
{
    public async Task<Result<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByUsernameAsync(request.Username, cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result.Failure<LoginResponseDto>(ResultCodes.Unauthorized, "Invalid username or password.");
        }

        user = await userRepository.GetWithRolesAsync(user.Id, cancellationToken);
        if (user is null)
        {
            return Result.Failure<LoginResponseDto>(ResultCodes.Unauthorized, "Invalid username or password.");
        }

        var (accessToken, expiresAt) = jwtTokenGenerator.GenerateAccessToken(user);
        var refreshTokenValue = jwtTokenGenerator.GenerateRefreshToken();
        var refreshTokenExpiresAt = dateTimeProvider.UtcNow.AddDays(tokenSettings.RefreshTokenExpirationDays);

        var refreshToken = RefreshToken.Create(user.Id, refreshTokenValue, refreshTokenExpiresAt);
        await refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new LoginResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresAt = expiresAt
        });
    }
}
