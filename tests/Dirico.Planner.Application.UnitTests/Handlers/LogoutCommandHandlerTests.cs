using Dirico.Planner.Application.Users.Commands.Logout;
using Dirico.Planner.Domain.Repositories;
using Dirico.Planner.Domain.Users;
using FluentAssertions;
using Moq;

namespace Dirico.Planner.Application.UnitTests.Handlers;

public class LogoutCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldRevokeRefreshToken_WhenTokenIsActive()
    {
        var refreshToken = RefreshToken.Create(Guid.NewGuid(), "refresh-token", DateTime.UtcNow.AddDays(1));

        var refreshTokenRepository = new Mock<IRefreshTokenRepository>(MockBehavior.Strict);
        refreshTokenRepository
            .Setup(x => x.GetByTokenAsync(refreshToken.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshToken);
        refreshTokenRepository
            .Setup(x => x.RevokeAsync(refreshToken, It.IsAny<CancellationToken>()))
            .Callback(() => refreshToken.Revoke())
            .Returns(Task.CompletedTask)
            .Verifiable();

        var unitOfWork = new Mock<IUnitOfWork>(MockBehavior.Strict);
        unitOfWork
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        var handler = new LogoutCommandHandler(
            refreshTokenRepository.Object,
            unitOfWork.Object);

        var result = await handler.Handle(new LogoutCommand(refreshToken.Token), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        refreshTokenRepository.Verify();
        refreshToken.IsRevoked.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFoundException_WhenTokenDoesNotExist()
    {
        var refreshTokenRepository = new Mock<IRefreshTokenRepository>(MockBehavior.Strict);
        refreshTokenRepository
            .Setup(x => x.GetByTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        var unitOfWork = new Mock<IUnitOfWork>(MockBehavior.Strict);

        var handler = new LogoutCommandHandler(refreshTokenRepository.Object, unitOfWork.Object);

        var result = await handler.Handle(new LogoutCommand("missing"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Code.Should().Be(Dirico.Planner.Application.Results.ResultCodes.NotFound);
    }

    [Fact]
    public async Task Handle_ShouldThrowUnauthorizedException_WhenTokenIsInactive()
    {
        var refreshToken = RefreshToken.Create(Guid.NewGuid(), "refresh-token", DateTime.UtcNow.AddDays(1));
        refreshToken.Revoke();

        var refreshTokenRepository = new Mock<IRefreshTokenRepository>(MockBehavior.Strict);
        refreshTokenRepository
            .Setup(x => x.GetByTokenAsync(refreshToken.Token, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshToken);

        var unitOfWork = new Mock<IUnitOfWork>(MockBehavior.Strict);

        var handler = new LogoutCommandHandler(refreshTokenRepository.Object, unitOfWork.Object);

        var result = await handler.Handle(new LogoutCommand(refreshToken.Token), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Code.Should().Be(Dirico.Planner.Application.Results.ResultCodes.Unauthorized);
    }
}
