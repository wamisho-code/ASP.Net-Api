using AspApi.Data;
using AspApi.Model.enums;

namespace AspApi.Seeder;

using AspApi.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class DbSeeder
{
    public static async Task SeedAdminAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        var adminEmail = config["AdminSeed:Email"];
        var adminPassword = config["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        var normalizedEmail = adminEmail.Trim().ToLower();
        var adminExists = await context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail);

        if (!adminExists)
        {
            var admin = new User
            {
                FullName = "Wamisho Siraj",
                Phone = "someoneoutthere",
                Email = normalizedEmail,
                Role = Role.ADMIN
            };

            admin.PasswordHash = passwordHasher.HashPassword(admin, adminPassword);

            context.Users.Add(admin);
            await context.SaveChangesAsync();
        }
    }
}
