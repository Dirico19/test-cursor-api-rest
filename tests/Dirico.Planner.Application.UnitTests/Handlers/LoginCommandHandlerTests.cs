using Dirico.Planner.Application.Abstractions;
using Dirico.Planner.Application.Users.Commands.Login;
using Dirico.Planner.Application.Users.DTOs;
using Dirico.Planner.Domain.Repositories;
using Dirico.Planner.Domain.Users;
using FluentAssertions;
using Moq;

namespace Dirico.Planner.Application.UnitTests.Handlers;

public class LoginCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnTokens_WhenCredentialsAreValid()
    {
        var username = "admin";
        var password = "Admin123!";
        var passwordHash = "hashed-password";
        var user = User.Create(username, passwordHash);
        var role = Role.Create("Administrator", "ADMIN");
        user.AssignRole(role);

        var userRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        userRepository
            .Setup(x => x.GetByUsernameAsync(username, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        userRepository
            .Setup(x => x.GetWithRolesAsync(user.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var refreshTokenRepository = new Mock<IRefreshTokenRepository>(MockBehavior.Strict);
        refreshTokenRepository
            .Setup(x => x.AddAsync(It.Is<RefreshToken>(token => token.UserId == user.Id), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask)
            .Verifiable();

        var passwordHasher = new Mock<IPasswordHasher>(MockBehavior.Strict);
        passwordHasher
            .Setup(x => x.Verify(password, passwordHash))
            .Returns(true);

        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>(MockBehavior.Strict);
        jwtTokenGenerator
            .Setup(x => x.GenerateAccessToken(user))
            .Returns(("access-token", DateTime.UtcNow.AddMinutes(60)));
        jwtTokenGenerator
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh-token");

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

        var handler = new LoginCommandHandler(
            userRepository.Object,
            refreshTokenRepository.Object,
            passwordHasher.Object,
            jwtTokenGenerator.Object,
            dateTimeProvider.Object,
            tokenSettings.Object,
            unitOfWork.Object);

        var result = await handler.Handle(new LoginCommand(username, password), CancellationToken.None);

        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.AccessToken.Should().Be("access-token");
        result.Value.RefreshToken.Should().Be("refresh-token");

        refreshTokenRepository.Verify();
    }

    [Fact]
    public async Task Handle_ShouldThrowUnauthorizedException_WhenCredentialsAreInvalid()
    {
        var userRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        userRepository
            .Setup(x => x.GetByUsernameAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var refreshTokenRepository = new Mock<IRefreshTokenRepository>(MockBehavior.Strict);
        var passwordHasher = new Mock<IPasswordHasher>(MockBehavior.Strict);
        var jwtTokenGenerator = new Mock<IJwtTokenGenerator>(MockBehavior.Strict);
        var dateTimeProvider = new Mock<IDateTimeProvider>(MockBehavior.Strict);
        var tokenSettings = new Mock<ITokenSettings>(MockBehavior.Strict);
        var unitOfWork = new Mock<IUnitOfWork>(MockBehavior.Strict);

        var handler = new LoginCommandHandler(
            userRepository.Object,
            refreshTokenRepository.Object,
            passwordHasher.Object,
            jwtTokenGenerator.Object,
            dateTimeProvider.Object,
            tokenSettings.Object,
            unitOfWork.Object);

        var result = await handler.Handle(new LoginCommand("admin", "wrong"), CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Code.Should().Be(Dirico.Planner.Application.Results.ResultCodes.Unauthorized);
    }
}
