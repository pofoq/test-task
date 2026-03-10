using Microsoft.Extensions.Options;
using task.Data;
using task.Entities;

namespace task.Services;

public interface ITerminalService
{
    public Task UpdateTerminals(CancellationToken cancellationToken);
}

public class TerminalService : ITerminalService
{
    private readonly ITerminalImportService _importService;
    private readonly ITerminalBulkRepository _terminalRepository;
    private readonly ILogger<TerminalService> _logger;
    private readonly AppSettings _appSettings;

    public TerminalService(
        ITerminalImportService importService,
        ILogger<TerminalService> logger,
        ITerminalBulkRepository terminalBulkRepository,
        IOptions<AppSettings> options)
    {
        _importService = importService;
        _logger = logger;
        _terminalRepository = terminalBulkRepository;
        _appSettings = options.Value;
    }

    public async Task UpdateTerminals(CancellationToken cancellationToken)
    {
        try
        {
            var oldTerminalsCount = await _terminalRepository.Truncate(cancellationToken);
            _logger.LogInformation("Удалено {OldCount} старых записей", oldTerminalsCount);

            var batch = new List<Office>(_appSettings.BatchSize);
            var total = 0;
            await foreach (var terminal in _importService.ReadFromFile(cancellationToken))
            {
                batch.Add(terminal);
                if (batch.Count == _appSettings.BatchSize)
                {
                    await _terminalRepository.BulkInsert(batch, cancellationToken);
                    total += batch.Count;
                    batch.Clear();
                }
            }

            if (batch.Count > 0)
            {
                await _terminalRepository.BulkInsert(batch, cancellationToken);
                total += batch.Count;
                batch.Clear();
            }

            _logger.LogInformation("Сохранено {NewCount} новых терминалов", total);
        }
        catch (TaskCanceledException)
        {
            _logger.LogWarning("Токен отмены. Импорт прерван");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка импорта");
        }
    }
}
