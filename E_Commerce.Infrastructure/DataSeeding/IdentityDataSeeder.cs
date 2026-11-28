using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Identity.Data;
using E_Commerce.Infrastructure.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.DataSeeding;

public class IdentityDataSeeder : IDataSeeder
{
    private readonly StoreIdentityDbContext dbContext;
    private readonly UserManager<ApplicationUser> userManager;
    private readonly RoleManager<IdentityRole> roleManager;

    public IdentityDataSeeder(StoreIdentityDbContext dbContext, UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        this.dbContext = dbContext;
        this.userManager = userManager;
        this.roleManager = roleManager;
    }
    public async Task SeedDataAsync()
    {
        var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
        if (pendingMigrations.Any())
            await dbContext.Database.MigrateAsync();

        if(!await roleManager.Roles.AnyAsync())
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
        }

        if(!await userManager.Users.AnyAsync())
        {
            var SuperAdmin = new ApplicationUser()
            {
                DisplayName = "Mariam Etafy",
                Email = "mariam@gmail.com",
                UserName = "MariamEtafy",
                PhoneNumber = "01096760837"
            };

            var creationResult = await userManager.CreateAsync(SuperAdmin,"P@ssw0rd");
            if (creationResult.Succeeded)
                await userManager.AddToRoleAsync(SuperAdmin, "SuperAdmin");
        }
    }
}
