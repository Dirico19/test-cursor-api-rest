using Dirico.Planner.Domain.Common;
using Dirico.Planner.Domain.Exceptions;

namespace Dirico.Planner.Domain.Users;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string Token { get; private set; } = string.Empty;
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public bool IsRevoked { get; private set; }

    public User User { get; private set; } = null!;

    private RefreshToken()
    {
    }

    public static RefreshToken Create(Guid userId, string token, DateTime expiresAt)
    {
        if (userId == Guid.Empty)
        {
            throw new BusinessRuleViolationException("User id is required.");
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new BusinessRuleViolationException("Token is required.");
        }

        if (expiresAt <= DateTime.UtcNow)
        {
            throw new BusinessRuleViolationException("Expiration must be in the future.");
        }

        return new RefreshToken
        {
            UserId = userId,
            Token = token,
            ExpiresAt = expiresAt
        };
    }

    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

    public bool IsActive => !IsRevoked && !IsExpired;

    public void Revoke()
    {
        if (IsRevoked)
        {
            return;
        }

        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
        MarkAsUpdated();
    }
}
