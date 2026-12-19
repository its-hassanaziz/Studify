using Microsoft.EntityFrameworkCore;
using Studify.Common;
using Studify.Models;

namespace Studify.Data;

// Applies pending EF Core migrations and guarantees the permanent Super Admin account exists.
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");

        await db.Database.MigrateAsync();

        // Ensure the permanent Super Admin account exists and retains Admin access
        var superAdminEmail = AppConstants.Roles.SuperAdminEmail;
        var superAdmin = await db.Users.FirstOrDefaultAsync(u => u.Email == superAdminEmail);
        if (superAdmin is null)
        {
            db.Users.Add(new User
            {
                FullName = "M Hassan Aziz",
                Email = superAdminEmail,
                Role = AppConstants.Roles.Admin,
                AuthProvider = AppConstants.AuthProviders.Firebase,
                SecurityStamp = Guid.NewGuid().ToString("N"),
                IsActive = true,
                ReceiveNewScholarshipAlerts = false,
                WelcomeEmailSent = true,
                CreatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
            logger.LogInformation("Bootstrapped permanent Super Admin account for {Email}.", superAdminEmail);
        }
        else if (superAdmin.Role != AppConstants.Roles.Admin || !superAdmin.IsActive)
        {
            superAdmin.Role = AppConstants.Roles.Admin;
            superAdmin.IsActive = true;
            superAdmin.SecurityStamp = Guid.NewGuid().ToString("N");
            superAdmin.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }

        // Optional extra admin bootstrap by email (Firebase login grants Admin role once verified)
        var adminEmail = config["InitialAdmin:Email"]?.Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(adminEmail))
        {
            return;
        }

        var existingUser = await db.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);
        if (existingUser is not null && existingUser.Role != AppConstants.Roles.Admin)
        {
            existingUser.Role = AppConstants.Roles.Admin;
            existingUser.IsActive = true;
            existingUser.SecurityStamp = Guid.NewGuid().ToString("N");
            existingUser.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            logger.LogInformation("Promoted configured InitialAdmin user {Email} to Admin role.", adminEmail);
        }
    }
}
