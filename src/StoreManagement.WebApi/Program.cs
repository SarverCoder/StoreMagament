using Hangfire;
using Microsoft.Extensions.FileProviders;
using StoreManagement.Application;
using StoreManagement.Application.Hubs;
using StoreManagement.DataAccess;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.WebApi.Extensions;
using StoreManagement.WebApi.Middlewares;
using System.Security.Authentication;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpContextAccessor();

builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureHttpsDefaults(listenOptions =>
    {
        listenOptions.SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13;
    });

    options.Configure(builder.Configuration.GetSection("Kestrel"));
});

builder.Services
    .AddPresentation(builder.Configuration)
    .AddApplication(builder.Environment, builder.Configuration)
    .AddDataAccess(builder.Configuration);

builder.Services.AddDirectoryBrowser();

var app = builder.Build();

using var scope = app.Services.CreateScope();

await AutomatedMigration.MigrateAsync(scope.ServiceProvider);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("v1/swagger.json", "Mebelim v1");
        opt.RoutePrefix = "swagger";
    });
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = []
});

app.UseCors("AllowSpecificOrigin");

app.UseDirectoryBrowser(new DirectoryBrowserOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images")),
    RequestPath = "/images"
});

app.UseAuthentication();
app.UseAuthorization();

app.ConfigureHangfireJobs();

app.MapHub<NotificationHub>("/notification");
app.MapHub<TicketHub>("/ticketHub");

app.MapControllers();

app.Run();
