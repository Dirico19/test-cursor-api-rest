using Dirico.Planner.Application.Abstractions;

namespace Dirico.Planner.Infrastructure.Services;

public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
