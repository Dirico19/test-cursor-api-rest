using Dirico.Planner.Application.Abstractions;
using Dirico.Planner.Application.Results;
using Dirico.Planner.Application.Users.Commands.Refresh;
using Dirico.Planner.Domain.Repositories;
using Dirico.Planner.Domain.Users;
using FluentAssertions;
using Moq;

namespace Dirico.Planner.Application.UnitTests.Handlers;

public class RefreshTokenCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldRotateTokens_WhenRefreshTokenIsActive()
    {
        var user = User.Create("admin", "hashed-password");
        var refreshToken = RefreshToken.Create(user.Id, "old-refresh-token", DateTime.UtcNow.AddDays(1));
        typeof(RefreshToken).GetProperty(nameof(RefreshToken.User))!.SetValue(refreshToken, user);

        var refreshTokenRepository = new Mock<IRefreshTokenRepository>(MockBehavior.Strict);
        refreshTokenRepository
            .Setup(x => x.GetByTokenWithUserAsync(refreshToken.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshToken);
        refreshTokenRepository
            .Setup(x => x.RevokeAsync(refreshToken, It.IsAny<CancellationToken>()))
            .Callback(() => refreshToken.Revoke())
            .Returns(Task.CompletedTask)
            .Verifiable();
        refreshTokenRepository
            .Setup(x => x.AddAsync(It.Is<RefreshToken>(token => token.UserId == user.Id), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask)
            .Verifiable();

        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>(MockBehavior.Strict);
        jwtTokenGenerator
            .Setup(x => x.GenerateAccessToken(user))
            .Returns(("new-access-token", DateTime.UtcNow.AddMinutes(15)));
        jwtTokenGenerator
            .Setup(x => x.GenerateRefreshToken())
            .Returns("new-refresh-token");

        var dateTimeProvider = new Mock<IDateTimeProvider>(MockBehavior.Strict);
        dateTimeProvider
            .SetupGet(x => x.UtcNow)
            .Returns(DateTime.UtcNow);

        var tokenSettings = new Mock<ITokenSettings>(MockBehavior.Strict);
        tokenSettings
            .SetupGet(x => x.RefreshTokenExpirationDays)
            .Returns(7);

        var unitOfWork = new Mock<IUnitOfWork>(MockBehavior.Strict);
        unitOfWork
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new RefreshTokenCommandHandler(
            refreshTokenRepository.Object,
            jwtTokenGenerator.Object,
            dateTimeProvider.Object,
            tokenSettings.Object,
            unitOfWork.Object);

        var result = await handler.Handle(
            new RefreshTokenCommand(refreshToken.Token),
            CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value!.AccessToken.Should().Be("new-access-token");
        result.Value.RefreshToken.Should().Be("new-refresh-token");
        refreshToken.IsRevoked.Should().BeTrue();
        refreshTokenRepository.Verify();
    }

    [Fact]
    public async Task Handle_ShouldReturnUnauthorized_WhenRefreshTokenIsInactive()
    {
        var refreshToken = RefreshToken.Create(Guid.NewGuid(), "refresh-token", DateTime.UtcNow.AddDays(1));
        refreshToken.Revoke();

        var refreshTokenRepository = new Mock<IRefreshTokenRepository>(MockBehavior.Strict);
        refreshTokenRepository
            .Setup(x => x.GetByTokenWithUserAsync(refreshToken.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshToken);

        var handler = new RefreshTokenCommandHandler(
            refreshTokenRepository.Object,
            Mock.Of<IJwtTokenGenerator>(),
            Mock.Of<IDateTimeProvider>(),
            Mock.Of<ITokenSettings>(),
            Mock.Of<IUnitOfWork>());

        var result = await handler.Handle(
            new RefreshTokenCommand(refreshToken.Token),
            CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Code.Should().Be(ResultCodes.Unauthorized);
    }
}
