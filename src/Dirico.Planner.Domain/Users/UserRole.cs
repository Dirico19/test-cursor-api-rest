using Dirico.Planner.Domain.Exceptions;

namespace Dirico.Planner.Domain.Users;

public class UserRole
{
    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }
    public User User { get; private set; } = null!;
    public Role Role { get; private set; } = null!;

    private UserRole()
    {
    }

    public static UserRole Create(User user, Role role)
    {
        if (user is null) throw new BusinessRuleViolationException("User is required for UserRole.");
        if (role is null) throw new BusinessRuleViolationException("Role is required for UserRole.");

        return new UserRole
        {
            UserId = user.Id,
            RoleId = role.Id,
            User = user,
            Role = role
        };
    }
}
