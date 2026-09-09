using Dirico.Planner.Domain.Common;
using Dirico.Planner.Domain.Exceptions;

namespace Dirico.Planner.Domain.Users;

public class User : BaseEntity
{
    public string Username { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    private readonly List<UserRole> _userRoles = [];
    public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();

    private User()
    {
    }

    public static User Create(string username, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new BusinessRuleViolationException("Username is required.");
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new BusinessRuleViolationException("Password hash is required.");
        }

        return new User
        {
            Username = username.Trim(),
            PasswordHash = passwordHash
        };
    }

    public void AssignRole(Role role)
    {
        if (role is null) throw new BusinessRuleViolationException("Role is required.");

        if (_userRoles.Any(userRole => userRole.RoleId == role.Id))
        {
            return;
        }

        _userRoles.Add(UserRole.Create(this, role));
    }

    public void UpdatePasswordHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new BusinessRuleViolationException("Password hash is required.");
        }

        PasswordHash = passwordHash;
        MarkAsUpdated();
    }
}
