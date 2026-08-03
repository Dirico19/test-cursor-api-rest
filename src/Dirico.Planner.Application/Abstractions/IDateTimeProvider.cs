namespace Dirico.Planner.Application.Abstractions;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
