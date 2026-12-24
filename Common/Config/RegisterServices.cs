using FastEndpoints;
using System.Reflection;
using Common.HttpClient;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Common.Broker;
using Common.Auth;

namespace Common;

public static partial class ServiceConfig
{
    public static IServiceCollection AddApplicationService(this IServiceCollection services, string[] corsOrigins, params Assembly[] assemblies)
    {
        services.AddCors(options => options.AddDefaultPolicy(policy => policy
            .WithOrigins(corsOrigins)
            .WithMethods("POST")
            .WithHeaders("Content-Type", "Authorization")));

        services
            .AddMemoryCache()
            .AddFastEndpoints()
            .AddHttpContextAccessor()
            .AddHttpClient<HttpClientService>().Services
            .AddAuthConfig()
            .AddSwaggerConfig(addApiKey:true);

        services.AddHttpClient(AuthService.SyncClientName)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
            .RedactLoggedHeaders(new[] { "X-Api-Key" });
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

            // Hosted Services
            var hostedServices = types.Where(x =>typeof(BackgroundService).IsAssignableFrom(x));
            foreach (var service in hostedServices) services.AddSingleton(typeof(IHostedService), service);
        }

        return services;
    }
}

public interface ISingleton { }
public interface IScoped { }
