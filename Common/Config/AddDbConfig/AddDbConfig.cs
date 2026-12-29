using Common.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Common;

public static partial class ServiceConfig
{
    public static IServiceCollection AddDbConfig<TDbContext>(this IServiceCollection services, IConfiguration configuration) where TDbContext : DbContext
    {
        var connection = configuration["ConnectionString"];
        var modifiedAtInterceptor = new ModifiedAtInterceptor();
        services.AddDbContextPool<TDbContext>(x =>
        {
            x.UseSqlServer(connection);
            x.AddInterceptors(modifiedAtInterceptor);
        });

        services.AddSingleton<ILoggerProvider, ApplicationLoggerProvider<TDbContext>>();
        return services;
    }
}
