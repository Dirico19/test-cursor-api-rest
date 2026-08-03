using Dirico.Planner.Domain.Users;

namespace Dirico.Planner.Application.Abstractions;

public interface IJwtTokenGenerator
{
    (string AccessToken, DateTime ExpiresAt) GenerateAccessToken(User user);
    string GenerateRefreshToken();
}
