using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StoreManagement.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IWebHostEnvironment env, IConfiguration configuration)
    {
        services.AddServices(env);

        services.RegisterAutoMapper();


        return services;
    }

    private static void AddServices(this IServiceCollection services, IWebHostEnvironment env)
    {
        
    }
    private static void RegisterAutoMapper(this IServiceCollection services)
    {
        
    }

}
