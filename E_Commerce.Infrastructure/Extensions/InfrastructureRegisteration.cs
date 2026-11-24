using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.DataSeeding;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Extensions;

public static class InfrastructureRegisteration
{
    public static IServiceCollection RegisterInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ECommerceDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

       services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        //services.AddScoped<typeof(IGenericRepository<>), typeof(GenericRepository<>) > ();
       services.AddScoped<IBasketRepository, BasketRepository>();
        services.AddSingleton<ICacheRepository, CacheRepository>();
        services.AddSingleton<IConnectionMultiplexer>(config =>
        {
            return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection")!);
        });
        
        return services;
    }
}
