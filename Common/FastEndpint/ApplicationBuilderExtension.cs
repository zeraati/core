using Common.Middleware;
using FastEndpoints.Swagger;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace FastEndpoints;

public static class ApplicationBuilderExtension
{
    public static WebApplication UseApplicationPipeline(this WebApplication app, string applicationName, bool enableRateLimiting = false)
    {
        app.UseMiddleware<TraceIdMiddleware>();
        app.UseGlobalExceptionHandler();
        app.UseHttpsRedirection();

        app.UseDefaultFiles();
        app.UseStaticFiles();

        app.UseRouting();
        app.UseCors();
        if (enableRateLimiting) app.UseRateLimiter();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseFastEndpoints(x =>
        {
            x.Endpoints.RoutePrefix = "api";
            x.Endpoints.Configurator = y =>
            {
                var permissions = y.AllowedPermissions;
                if (permissions is null) return;
                for (var i = 0; i < permissions.Count; i++) permissions[i] = $"{applicationName}.{permissions[i]}";
            };
        });
        app.UseSwaggerGen();

        app.Map("/api/{**path}", () => Results.NotFound());
        app.MapFallbackToFile("index.html");

        return app;
    }
}

