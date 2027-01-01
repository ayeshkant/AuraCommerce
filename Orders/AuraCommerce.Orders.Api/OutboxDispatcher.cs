using AuraCommerce.Orders.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AuraCommerce.Orders.Api
{
    public class OutboxDispatcher(IServiceScopeFactory scopeFactory, ILogger<OutboxDispatcher> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    await DispatchAsync(stoppingToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    logger.LogError(ex, "Outbox dispatch failed");
                }
            }
        }

        private async Task DispatchAsync(CancellationToken ct)
        {
            using var scope = scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<OrderDbContext>();

            var messages = await db.OutboxMessages
                .Where(m => m.ProcessedOn == null)
                .OrderBy(m => m.OccurredOn)
                .Take(20)
                .ToListAsync(ct);

            foreach (var message in messages)
            {
                // Stand-in until a message broker is added
                logger.LogInformation("Publishing {EventType} {MessageId}", message.EventType, message.Id);

                message.MarkAsProcessed();
                await db.SaveChangesAsync(ct);
            }
        }
    }
}
