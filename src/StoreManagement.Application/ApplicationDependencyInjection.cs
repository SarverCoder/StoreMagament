using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StoreManagement.Application.Helpers.GenerateJwt;
using StoreManagement.Application.Helpers.PasswordHasher;
using StoreManagement.Application.Helpers.SmsProvider;
using StoreManagement.Application.Services;
using StoreManagement.Application.Services.Implementations;

namespace StoreManagement.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IWebHostEnvironment env, IConfiguration configuration)
    {
        services.AddServices(env);

        services.RegisterAutoMapper();

        services.AddHttpServices();

        return services;
    }

    private static void AddServices(this IServiceCollection services, IWebHostEnvironment env)
    {
        services.AddScoped<IStoreService, StoreService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IImageService, ImageService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IJwtTokenHandler, JwtTokenHandler>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IDemoRequestService, DemoRequestService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<ITariffService, TariffService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ISmsService, SmsService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IChatService, ChatService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IConversationService, ConversationService>();
        services.AddScoped<IRatingService, RatingService>();
        services.AddScoped<ISmsTokenProvider, SmsTokenProvider>();
        services.AddScoped<ISmsProvider, SmsProvider>();
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IPaymentSystemService, PaymentSystemService>();
        services.AddScoped<IDebtService, DebtService>();
        services.AddScoped<IVerificationService, VerificationService>();
        services.AddScoped<IBannerService, BannerService>();
        services.AddScoped<IStoreTariffManagementService, StoreTariffManagementService>();

    }
    private static void RegisterAutoMapper(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(IStoreService));
    }

    private static void AddHttpServices(this IServiceCollection services)
    {
        services.AddHttpClient<SmsTokenProvider>();
        services.AddHttpClient<SmsProvider>();
        services.AddHttpClient<PaymentSystemService>();
    }

}
