using Hangfire;
using Microsoft.Extensions.FileProviders;
using StoreManagement.Application;
using StoreManagement.Application.Hubs;
using StoreManagement.DataAccess;
using StoreManagement.DataAccess.Persistence;
using StoreManagement.WebApi.Extensions;
using StoreManagement.WebApi.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpContextAccessor();

builder.WebHost.ConfigureKestrel(options =>
{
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
        opt.RoutePrefix = "swagger";
        opt.SwaggerEndpoint("v1/swagger.json", "Mebelim api v1");
    });
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseCors("AllowSpecificOrigin");

app.UseDirectoryBrowser(new DirectoryBrowserOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images")),
    RequestPath = "/images"
});

app.UseAuthentication();

app.UseAuthorization();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [] 
});

app.ConfigureHangfireJobs();

app.MapHub<NotificationHub>("/notificationHub");

app.MapHub<TicketHub>("/ticketHub");

app.MapControllers();

app.Run();
