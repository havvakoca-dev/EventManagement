
using EventManagement.Data.Entities;
using Microsoft.AspNetCore.Identity;

namespace EventManagement.Data.Seeding;

public class DbSeeder(UserManager<ApplicationUser> userManager)
{
    public async Task SeedAdminAsync(string? email, string? password)
    {
        // If the config is not set (e.g. a fresh environment), exit quietly so the app does not crash.
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;

        // Skip if the admin already exists: this runs on every startup, so it must be idempotent.
        if (await userManager.FindByEmailAsync(email) is not null)
            return;

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = "Administrator"
        };

        var result = await userManager.CreateAsync(admin, password);
        if (!result.Succeeded)
        {
            // Fail loudly instead of swallowing the error, otherwise a missing admin is hard to diagnose.
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Admin could not be created: {errors}");
        }

        await userManager.AddToRoleAsync(admin, "Admin");
    }
}