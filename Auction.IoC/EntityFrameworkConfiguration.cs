using Auction.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Auction.IoC;

public static class EntityFrameworkConfiguration
{
    public static void AddEntityFrameworkConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("Connection string 'SqlServer' nao configurada.");

        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
    }
}
