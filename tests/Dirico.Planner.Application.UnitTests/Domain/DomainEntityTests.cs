using Dirico.Planner.Domain.Users;
using Dirico.Planner.Domain.Exceptions;
using FluentAssertions;

namespace Dirico.Planner.Application.UnitTests.Domain;

public class DomainEntityTests
{
    [Fact]
    public void User_Create_ShouldThrow_WhenUsernameIsEmpty()
    {
        FluentActions.Invoking(() => User.Create(string.Empty, "hash"))
            .Should().Throw<BusinessRuleViolationException>();
    }

    [Fact]
    public void Role_Create_ShouldThrow_WhenCodeIsEmpty()
    {
        FluentActions.Invoking(() => Role.Create("Administrator", string.Empty))
            .Should().Throw<BusinessRuleViolationException>();
    }

    [Fact]
    public void User_AssignRole_ShouldAddRoleOnlyOnce()
    {
        var user = User.Create("testuser", "hash");
        var role = Role.Create("Administrator", "ADMIN");

        user.AssignRole(role);
        user.AssignRole(role);

        user.UserRoles.Should().ContainSingle();
        user.UserRoles.Should().OnlyContain(userRole => userRole.RoleId == role.Id);
    }

    [Fact]
    public void RefreshToken_Create_ShouldThrow_WhenExpiresAtIsInPast()
    {
        FluentActions.Invoking(() => RefreshToken.Create(Guid.NewGuid(), "token", DateTime.UtcNow.AddMinutes(-1)))
            .Should().Throw<BusinessRuleViolationException>();
    }

    [Fact]
    public void RefreshToken_IsActive_ShouldBeTrue_WhenNotExpiredAndNotRevoked()
    {
        var refreshToken = RefreshToken.Create(Guid.NewGuid(), "token", DateTime.UtcNow.AddMinutes(10));

        refreshToken.IsActive.Should().BeTrue();
        refreshToken.IsExpired.Should().BeFalse();
    }

    [Fact]
    public void RefreshToken_Revoke_ShouldMarkTokenAsRevoked()
    {
        var refreshToken = RefreshToken.Create(Guid.NewGuid(), "token", DateTime.UtcNow.AddMinutes(10));

        refreshToken.Revoke();

        refreshToken.IsRevoked.Should().BeTrue();
        refreshToken.RevokedAt.Should().NotBeNull();
    }
}
