using System.Text.Json;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Wallet.Infrastructure.Persistence.Context;

namespace Wallet.Infrastructure.Persistence.Outbox;

public class OutboxProcessor : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OutboxProcessor> _logger;
    private const int MaxRetries = 5;

    public OutboxProcessor(IServiceScopeFactory scopeFactory, ILogger<OutboxProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();

                var db = scope.ServiceProvider.GetRequiredService<WalletDbContext>();
                var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();
                await using var tx = await db.Database.BeginTransactionAsync(stoppingToken);
                var messages = await db.OutboxMessages.FromSqlRaw("""
                                                                  SELECT TOP (20) * FROM OutboxMessage WITH (UPDLOCK,READPAST)
                                                                  WHERE ProcessedAtUtc IS NULL AND RetryCount < 5
                                                                  ORDER BY OccurredAtUtc
                                                                  """).ToListAsync(stoppingToken);
                if (messages.Count > 0)
                {
                    foreach (var message in messages)
                        try
                        {
                            var type = Type.GetType(message.EventType) ??
                                       throw new InvalidOperationException(
                                           $"Unknown event type: {message.EventType}");

                            var payload = JsonSerializer.Deserialize(message.Payload, type) ??
                                          throw new InvalidOperationException(
                                              $"Failed to deserialize message {message.Id}");
                            await publishEndpoint.Publish(payload, type, ctx => ctx.MessageId = message.Id,
                                stoppingToken);
                            message.MarkAsProcessed();
                        }
                        catch (Exception e)
                        {
                            message.RecordFailure(e.Message);
                            if (message.RetryCount >= MaxRetries)
                                _logger.LogCritical(
                                    e,
                                    "Poison outbox message {MessageId} reached max retries ({MaxRetries})",
                                    message.Id,
                                    MaxRetries);
                            else
                                _logger.LogError(
                                    e,
                                    "Failed publishing outbox message {MessageId} (attempt {RetryCount})",
                                    message.Id,
                                    message.RetryCount);
                        }

                    await db.SaveChangesAsync(stoppingToken);
                }

                await tx.CommitAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error in Payment OutboxProcessor loop");
            }


            try
            {
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}