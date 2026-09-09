using Dirico.Planner.Infrastructure.Settings;
using Dirico.Planner.Infrastructure.Persistence;
using Dirico.Planner.Domain.Users;
using Dirico.Planner.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Dirico.Planner.Infrastructure;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var adminUserSettings = scope.ServiceProvider.GetRequiredService<AdminUserSettings>();

        await dbContext.Database.MigrateAsync();

        var adminRole = await EnsureRoleAsync(dbContext, "Administrator", "ADMIN");
        await EnsureRoleAsync(dbContext, "User", "USER");

        if (!string.IsNullOrWhiteSpace(adminUserSettings.Username) &&
            !string.IsNullOrWhiteSpace(adminUserSettings.Password))
        {
            await EnsureAdminUserAsync(dbContext, passwordHasher, adminUserSettings, adminRole);
        }
    }

    private static async Task<Role> EnsureRoleAsync(ApplicationDbContext dbContext, string name, string code)
    {
        var role = await dbContext.Roles.FirstOrDefaultAsync(existing => existing.Code == code);
        if (role is not null)
        {
            return role;
        }

        role = Role.Create(name, code);
        await dbContext.Roles.AddAsync(role);
        await dbContext.SaveChangesAsync();
        return role;
    }

    private static async Task EnsureAdminUserAsync(
        ApplicationDbContext dbContext,
        IPasswordHasher passwordHasher,
        AdminUserSettings adminUserSettings,
        Role adminRole)
    {
        var existingAdmin = await dbContext.Users
            .FirstOrDefaultAsync(user => user.Username == adminUserSettings.Username);

        if (existingAdmin is not null)
        {
            return;
        }

        var adminUser = User.Create(
            adminUserSettings.Username.Trim(),
            passwordHasher.Hash(adminUserSettings.Password));

        adminUser.AssignRole(adminRole);
        await dbContext.Users.AddAsync(adminUser);
        await dbContext.SaveChangesAsync();
    }
}
