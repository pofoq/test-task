using Microsoft.Extensions.Options;
using task.Services;

namespace task;

public sealed class Worker : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<Worker> _logger;
    private readonly AppSettings _settings;

    public Worker(IServiceProvider serviceProvider, ILogger<Worker> logger, IOptions<AppSettings> options)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _settings = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            if (await WaitAndCheckIsCancelled(stoppingToken) == WaitResult.Stop)
                break;
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var terminalService = scope.ServiceProvider.GetRequiredService<ITerminalService>();
                await terminalService.UpdateTerminals(stoppingToken);
            }
            catch (TaskCanceledException)
            {
                _logger.LogWarning("Токен отмены. Выполнение сервиса прервано");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка сервиса");
            }
        }
    }

    private DateTime GetNextRunTime()
    {
#if DEBUG
        return DateTime.Now.AddSeconds(5);
#endif
        return DateTime.Now.Date.AddDays(1).Add(_settings.StartupTime);
    }

    private async Task<WaitResult> WaitAndCheckIsCancelled(CancellationToken stoppingToken)
    {
        var nextRunTime = GetNextRunTime();
        _logger.LogDebug("Время следующего запуска {nextRunTime}", nextRunTime.ToString("yyyy-MM-dd HH:mm:ss"));
        while (!stoppingToken.IsCancellationRequested)
        {
            if (DateTime.Now >= nextRunTime)
                return WaitResult.Run;
            try
            {
                await Task.Delay(_settings.DelayTime, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                _logger.LogWarning("Токен отмены. Ожидание прервано");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка ожидания");
            }
        }

        return WaitResult.Stop;
    }

    private enum WaitResult
    {
        Run,
        Stop
    }
}
