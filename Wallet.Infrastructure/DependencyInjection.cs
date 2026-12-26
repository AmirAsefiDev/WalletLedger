using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wallet.Application.Common.Interfaces.Infrastructure;
using Wallet.Application.Common.Interfaces.Persistence;
using Wallet.Application.Common.Interfaces.Persistence.Data;
using Wallet.Infrastructure.Clients;
using Wallet.Infrastructure.Messaging;
using Wallet.Infrastructure.Messaging.Consumers;
using Wallet.Infrastructure.Persistence.Dapper;
using Wallet.Infrastructure.Persistence.Inbox;
using Wallet.Infrastructure.Persistence.Outbox;
using Wallet.Infrastructure.Persistence.Repositories;

namespace Wallet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddWalletInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddMassTransit(x =>
        {
            x.AddConsumer<PaymentSucceededConsumer>();
            x.AddConsumer<PaymentFailedConsumer>();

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
        services.AddScoped<IInboxProcessor, InboxProcessor>();

        return services;
    }
}