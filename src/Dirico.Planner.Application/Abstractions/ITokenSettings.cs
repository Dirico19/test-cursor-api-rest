namespace Dirico.Planner.Application.Abstractions;

public interface ITokenSettings
{
    int RefreshTokenExpirationDays { get; }
}
