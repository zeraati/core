global using Common;
global using FastEndpoints;
global using Microsoft.EntityFrameworkCore;

using App;
using App.Feature;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddApplicationService(AppConfig.CorsOrigins)
    .AddAuthApiKeyConfig<ApiKeyHandler>()
    .AddDbConfig<AppDbContext>(builder.Configuration)
    .AddLoginRateLimit();


var app = builder.Build();
app.UseApplicationPipeline(AppConfig.AppName, enableRateLimiting: true);
app.Run();



