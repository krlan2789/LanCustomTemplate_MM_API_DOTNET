using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NotificationModule.Contracts;
using Shared.Abstractions;
using System.Diagnostics;

namespace NotificationModule.Orchestrators;

public class NotificationChannelDispatcher(IServiceProvider provider, ILogger<NotificationChannelDispatcher> logger, IUnitOfWork unitOfWork) : BackgroundService
{
    private readonly IServiceProvider _provider = provider;
    private readonly ILogger<NotificationChannelDispatcher> _logger = logger;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            using var scope = _provider.CreateScope();
            var readRepository = scope.ServiceProvider.GetRequiredService<INotificationReadRepository>();
            var channels = scope.ServiceProvider.GetServices<INotificationChannel<INotificationChannelPayload>>();

            var entries = await readRepository.GetPendingAsync(32, ct);

            for (int a = 0; a < entries.Count; a++)
            {
                var entry = entries[a];
                await _unitOfWork.ExecuteAsync(async () =>
                {
                    try
                    {
                        var channel = channels.FirstOrDefault(x => x.ChannelName == entry.Channel);
                        if (channel == null)
                        {
                            var msg = $"Channel '{entry.Channel}' for entry {entry.Id} not found.";
                            _logger.LogError(msg);
                            throw new InvalidOperationException(msg);
                        }
                        if (entry.Payload == null)
                        {
                            var msg = $"Payload for entry {entry.Id} is null.";
                            _logger.LogError(msg);
                            throw new InvalidOperationException(msg);
                        }
                        var sw = Stopwatch.StartNew();
                        await channel.SendAsync(entry.Payload, ct);
                        entry.MarkSent();
                        sw.Stop();
                        _logger.LogInformation("Delivered {Channel} notification {Id} in {Ms}ms", entry.Channel, entry.Id, sw.ElapsedMilliseconds);
                    } catch (Exception ex)
                    {
                        entry.RegisterFailure(ex.Message);
                        _logger.LogError(ex, "Notification delivery failed: {Id}", entry.Id);
                    }
                }, readRepository, ct);
            }

            await Task.Delay(TimeSpan.FromSeconds(2), ct);
        }
    }
}
