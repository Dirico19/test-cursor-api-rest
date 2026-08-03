namespace Dirico.Planner.Application.Users.DTOs;

public sealed class LogoutRequestDto
{
    public string RefreshToken { get; init; } = string.Empty;
}
