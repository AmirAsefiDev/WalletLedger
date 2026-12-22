using Ledger.Application.Common.Interfaces.Infrastructure;
using Ledger.Application.Common.Interfaces.Persistence;
using Ledger.Application.Common.Interfaces.Persistence.Data;
using Ledger.Infrastructure.Messaging;
using Ledger.Infrastructure.Messaging.Consumers;
using Ledger.Infrastructure.Persistence.Dapper;
using Ledger.Infrastructure.Persistence.Inbox;
using Ledger.Infrastructure.Persistence.Repositories;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ledger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        services.AddScoped<IInboxProcessor, InboxProcessor>();

        services.AddMassTransit(x =>
        {
            x.AddConsumer<WalletTopUpCompletedConsumer>();
            x.AddConsumer<TransferCompletedConsumer>();
            x.AddConsumer<TransferCompletedFaultConsumer>();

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
        services.AddScoped<IIntegrationEventPublisher, MassTransitEventPublisher>();
        services.AddScoped<ILedgerRepository, LedgerRepository>();
        return services;
    }
}