namespace Dirico.Planner.Application.Users.DTOs;

public sealed class UserDto
{
    public Guid Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public IReadOnlyList<string> Roles { get; init; } = [];
}
