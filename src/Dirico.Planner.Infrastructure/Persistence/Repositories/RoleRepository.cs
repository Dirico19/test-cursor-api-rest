using Dirico.Planner.Domain.Repositories;
using Dirico.Planner.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace Dirico.Planner.Infrastructure.Persistence.Repositories;

public sealed class RoleRepository(ApplicationDbContext dbContext) : IRoleRepository
{
    public async Task<Role?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Roles
            .FirstOrDefaultAsync(role => role.Id == id, cancellationToken);
    }

    public async Task<Role?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await dbContext.Roles
            .FirstOrDefaultAsync(role => role.Code == code.ToUpperInvariant(), cancellationToken);
    }

    public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Roles
            .OrderBy(role => role.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Role role, CancellationToken cancellationToken = default)
    {
        await dbContext.Roles.AddAsync(role, cancellationToken);
    }
}
