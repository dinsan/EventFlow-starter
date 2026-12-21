using EventFlow.Application.Abstractions.Persistence;
using EventFlow.Infrastructure.Persistence;
using EventFlow.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EventFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<EventFlowDbContext>(options =>
            options.UseNpgsql("Host=localhost;Port=5432;Database=eventflow;Username=eventflow;Password=local_dev_only_change_me"));
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IEndpointRepository, EndpointRepository>();
        services.AddScoped<IWebhookEndpointRepository, EndpointRepository>();
        services.AddScoped<IDeliveryRepository, DeliveryRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("EventFlow")
            ?? throw new InvalidOperationException("ConnectionStrings:EventFlow is required.");

        services.AddDbContext<EventFlowDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<IEventRepository, EventRepository>();
        services.AddScoped<IEndpointRepository, EndpointRepository>();
        services.AddScoped<IWebhookEndpointRepository, EndpointRepository>();
        services.AddScoped<IDeliveryRepository, DeliveryRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
