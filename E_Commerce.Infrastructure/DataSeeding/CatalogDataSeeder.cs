using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Common;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Product;
using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace E_Commerce.Infrastructure.DataSeeding;

public class CatalogDataSeeder(ECommerceDbContext dbContext) : IDataSeeder
{
    public async Task SeedDataAsync()
    {
        try
        {
            var pendingMigrations = await dbContext.Database.GetPendingMigrationsAsync();
            if(pendingMigrations.Any())
                await dbContext.Database.MigrateAsync();

            var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

            await SeedIfEmpty<ProductBrand, int>(seedRoot, "brands.json");
            await SeedIfEmpty<ProductType, int>(seedRoot, "types.json");
            await SeedIfEmpty<Product, int>(seedRoot, "products.json");
            await SeedIfEmpty<DeliveryMethod, int>(seedRoot, "delivery.json");

            await dbContext.SaveChangesAsync();
        }
        catch(Exception ex) 
        {

        }
    }

    private async Task SeedIfEmpty<T, TKey>(string rootPath, string fileName) where T : BaseEntity<TKey>
    {
        if (await dbContext.Set<T>().AnyAsync())
            return;

        var filePath = Path.Combine(rootPath, fileName);

        using var fileStream = File.OpenRead(filePath);

        var options = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        };

        var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream);
        
        if(items?.Any() ?? false)
            dbContext.Set<T>().AddRange(items);
    }
}
