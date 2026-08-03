using Dirico.Planner.Domain.Common;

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
            throw new ArgumentException("Role name is required.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Role code is required.", nameof(code));
        }

        return new Role
        {
            Name = name.Trim(),
            Code = code.Trim().ToUpperInvariant()
        };
    }
}
