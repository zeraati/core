using Common.Auth;
using Common.Broker;
using FastEndpoints;
using Common.HttpClient;
using System.Reflection;
using FastEndpoints.Swagger;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace Common;

public static partial class ServiceConfig
{
    public static IServiceCollection AddApplicationService(this IServiceCollection services, string[] corsOrigins, params Assembly[] assemblies)
    {
        services.AddCors(options => options.AddDefaultPolicy(policy => 
            policy.WithOrigins(corsOrigins).WithMethods("POST").WithHeaders("Content-Type", "Authorization")));

        services
            .AddMemoryCache()
            .AddFastEndpoints()
            .AddHttpContextAccessor()
            .AddHttpClient<HttpClientService>().Services
            .AddAuthConfig()
            .SwaggerDocument();

        services.AddHttpClient();
        services.AddScoped<AuthService>();
        services.AddScoped<BrokerService>();

        foreach (var assembly in assemblies.Append(Assembly.GetCallingAssembly()).Distinct())
        {
            var types = assembly.GetTypes().Where(x => x.IsClass && !x.IsAbstract).ToList();

            // Singleton Services
            var singletonServices = types.Where(x => typeof(ISingleton).IsAssignableFrom(x));
            foreach (var service in singletonServices) services.AddSingleton(service);

            // Scoped Services
            var scopedServices = types.Where(x => typeof(IScoped).IsAssignableFrom(x));
            foreach (var service in scopedServices) services.AddScoped(service);

            // Transient Services
            var transientServices = types.Where(x => typeof(ITransient).IsAssignableFrom(x));
            foreach (var service in transientServices) services.AddTransient(service);

            // Hosted Services
            var hostedServices = types.Where(x =>typeof(BackgroundService).IsAssignableFrom(x));
            foreach (var service in hostedServices) services.AddSingleton(typeof(IHostedService), service);
        }

        return services;
    }
}

public interface ISingleton { }
public interface IScoped { }
public interface ITransient { }
