using Lab6.Infrastructure.Initializer;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Infrastructure;

public static class AddInfrastructure
{
    public static void AddInfrastructureLayer(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => 
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
        
        services.AddScoped<IDbInitializer, DbInitializer>();
        services.AddLogging();
    }
}