using Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application.Common.Interfaces.Data;
using Payment.Application.Common.Interfaces.Infrastructure;
using Payment.Application.Common.Interfaces.Infrastructure.Providers;
using Payment.Application.Common.Interfaces.Persistence;
using Payment.Infrastructure.Messaging;
using Payment.Infrastructure.Persistence.Dapper;
using Payment.Infrastructure.Persistence.Outbox;
using Payment.Infrastructure.Persistence.Repositories;
using Payment.Infrastructure.Providers;

namespace Payment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddSingleton<IFakePaymentProvider, FakePaymentProvider>();
        services.AddMassTransit(x =>
        {
            x.SetKebabCaseEndpointNameFormatter();
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMq:Host"] ?? "localhost", "/", h =>
                {
                    h.Username(configuration["RabbitMq:Username"] ?? "guest");
                    h.Password(configuration["RabbitMq:Password"] ?? "guest");
                });
                cfg.UseMessageRetry(r => r.Exponential(3, TimeSpan.FromSeconds(1),
                    TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(1)));
                cfg.ConfigureEndpoints(context);
            });
        });
        //services.AddScoped<IIntegrationEventPublisher, MassTransitEventPublisher>();
        services.AddScoped<IIntegrationEventPublisher, OutboxIntegrationEventPublisher>();
        services.AddHostedService<OutboxProcessor>();
        return services;
    }
}