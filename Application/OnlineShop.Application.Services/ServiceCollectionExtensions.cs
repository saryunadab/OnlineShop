using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Application.Services.Abstractions;

namespace OnlineShop.Application.Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IOrdersApplicationService, OrdersApplicationService>();

        return services;
    }
}
