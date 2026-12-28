global using Common;
global using FastEndpoints;
global using Microsoft.EntityFrameworkCore;

using App;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddApplicationService(AppConfig.CorsOrigins)
    .AddDbConfig<AppDbContext>(builder.Configuration);


var app = builder.Build();
app.UseApplicationPipeline(AppConfig.AppName, enableRateLimiting: true);
app.Run();



