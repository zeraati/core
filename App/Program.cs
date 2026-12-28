global using Common;
global using FastEndpoints;
global using Microsoft.EntityFrameworkCore;

using App;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddApplicationService<ApiKeyHandler>(AppConfig.CorsOrigins)
    .AddDbConfig<AppDbContext>(builder.Configuration)
    .AddLoginRateLimit();


var app = builder.Build();
app.UseApplicationPipeline(AppConfig.AppName, enableRateLimiting: true);
app.Run();



