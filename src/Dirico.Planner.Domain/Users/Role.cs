using Dirico.Planner.Domain.Common;
using Dirico.Planner.Domain.Exceptions;

namespace Dirico.Planner.Domain.Users;

public class Role : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;

    private readonly List<UserRole> _userRoles = [];
    public IReadOnlyCollection<UserRole> UserRoles => _userRoles.AsReadOnly();

    private Role()
    {
    }

    public static Role Create(string name, string code)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new BusinessRuleViolationException("Role name is required.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new BusinessRuleViolationException("Role code is required.");
        }

        return new Role
        {
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant()
        };
    }
}
