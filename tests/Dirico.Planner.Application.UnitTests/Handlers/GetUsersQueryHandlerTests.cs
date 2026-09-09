using Dirico.Planner.Application.Users.DTOs;
using Dirico.Planner.Application.Users.Queries.GetUsers;
using Dirico.Planner.Application.Results;
using Dirico.Planner.Domain.Repositories;
using Dirico.Planner.Domain.Users;
using FluentAssertions;
using Moq;

namespace Dirico.Planner.Application.UnitTests.Handlers;

public class GetUsersQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnAllUsersExceptCurrentUser()
    {
        var currentUserId = Guid.NewGuid();
        var otherUser = User.Create("user1", "hash");
        var role = Role.Create("User", "USER");
        otherUser.AssignRole(role);

        var userRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        userRepository
            .Setup(x => x.GetAllExceptAsync(currentUserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User> { otherUser });

        var handler = new GetUsersQueryHandler(userRepository.Object);

        var result = await handler.Handle(new GetUsersQuery(currentUserId), CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().ContainSingle();
        result.Value[0].Id.Should().Be(otherUser.Id);
    }
}
