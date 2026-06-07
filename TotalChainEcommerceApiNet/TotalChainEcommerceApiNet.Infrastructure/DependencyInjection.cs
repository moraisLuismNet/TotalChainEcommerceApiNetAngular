using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Application.Services;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Domain.Models;
using TotalChainEcommerceApiNet.Infrastructure.Audit;
using TotalChainEcommerceApiNet.Infrastructure.Auth;
using TotalChainEcommerceApiNet.Infrastructure.Email;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.UoW;
using TotalChainEcommerceApiNet.Infrastructure.Services;

namespace TotalChainEcommerceApiNet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>() ?? throw new InvalidOperationException("Database settings not configured");

        services.AddDbContext<TotalChainEcommerceApiNetContext>((sp, options) =>
        {
            switch (databaseSettings.Provider)
            {
                case "SqlServer":
                    options.UseSqlServer(databaseSettings.ConnectionStrings.SqlServer);
                    break;
                case "MySQL":
                    options.UseMySql(databaseSettings.ConnectionStrings.MySQL, ServerVersion.AutoDetect(databaseSettings.ConnectionStrings.MySQL));
                    break;
                case "PostgreSQL":
                    options.UseNpgsql(databaseSettings.ConnectionStrings.PostgreSQL);
                    break;
                case "SQLite":
                    options.UseSqlite(databaseSettings.ConnectionStrings.SQLite);
                    break;
                default:
                    throw new ArgumentException($"Unsupported database provider: {databaseSettings.Provider}");
            }
            options.AddInterceptors(sp.GetRequiredService<AuditInterceptor>());
            options.UseQueryTrackingBehavior(QueryTrackingBehavior.TrackAll);
        });

        // Audit interceptor
        services.AddScoped<AuditInterceptor>();

        // Repositories
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ISubCategoryRepository, SubCategoryRepository>();
        services.AddScoped<IReferenceRepository, ReferenceRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICartDetailRepository, CartDetailRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IEmailQueueRepository, EmailQueueRepository>();
        services.AddScoped<IKardexRepository, KardexRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();
        services.AddScoped<INotificationQueueRepository, NotificationQueueRepository>();
        services.AddScoped<IShipmentRepository, ShipmentRepository>();

        // UoW
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ISubCategoryService, SubCategoryService>();
        services.AddScoped<IReferenceService, ReferenceService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<ICartDetailService, CartDetailService>();
        services.AddScoped<IEmailQueueService, EmailQueueService>();
        services.AddScoped<IKardexService, KardexService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IStripeService, StripeService>();
        services.AddHttpClient<IEmailService, EmailService>();
        services.AddScoped<IOpenWASessionService, OpenWASessionService>();
        services.AddHttpClient<IWhatsAppProvider, OpenWAWhatsAppProvider>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddHostedService<NotificationBackgroundService>();
        services.AddScoped<IShipmentService, ShipmentService>();
        services.AddHostedService<ShipmentStatusBackgroundService>();
        services.AddHttpClient<IGeocodingService, GeocodingService>();

        // Auth
        services.AddTransient<IHashService, HashService>();
        services.AddScoped<SecurityHelper>();

        return services;
    }
}
