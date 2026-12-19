using Microsoft.Extensions.Options;
using Studify.Common.Settings;
using Studify.Services.Interfaces;

namespace Studify.Services;

// Thread-safe signal used by services to wake up the background worker immediately when a new scholarship, update, or subscription happens.
public class NotificationSignal : INotificationSignal
{
    private readonly SemaphoreSlim _semaphore = new(0, 1);

    public void RequestAlertScan()
    {
        if (_semaphore.CurrentCount == 0)
        {
            try
            {
                _semaphore.Release();
            }
            catch (SemaphoreFullException)
            {
                // Already signaled
            }
        }
    }

    public Task WaitAsync(TimeSpan timeout, CancellationToken ct = default) =>
        _semaphore.WaitAsync(timeout, ct);
}

// Background service that periodically queues deadline reminders, scholarship update alerts, and new scholarship alerts, then dispatches pending emails.
public class NotificationBackgroundWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly INotificationSignal _signal;
    private readonly NotificationSettings _settings;
    private readonly ILogger<NotificationBackgroundWorker> _logger;

    public NotificationBackgroundWorker(IServiceScopeFactory scopeFactory, INotificationSignal signal,
        IOptions<NotificationSettings> settings, ILogger<NotificationBackgroundWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _signal = signal;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_settings.Enabled)
        {
            _logger.LogInformation("NotificationBackgroundWorker is disabled via settings.");
            return;
        }

        // Brief startup delay so database initialization completes first
        await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);

        var interval = TimeSpan.FromMinutes(Math.Max(1, _settings.IntervalMinutes));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunCycleAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during notification background cycle");
            }

            await _signal.WaitAsync(interval, stoppingToken);
        }
    }

    private async Task RunCycleAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();

        var deadlines = await notifications.QueueDeadlineRemindersAsync(ct);
        var updates = await notifications.QueueScholarshipUpdateAlertsAsync(ct);
        var newMatches = await notifications.QueueNewScholarshipAlertsAsync(ct);
        var sent = await notifications.DispatchPendingAsync(50, ct);

        if (deadlines + updates + newMatches + sent > 0)
        {
            _logger.LogInformation(
                "Notification cycle complete: {Deadlines} deadline alerts, {Updates} update alerts, {NewMatches} new scholarship alerts queued; {Sent} emails sent.",
                deadlines, updates, newMatches, sent);
        }
    }
}
