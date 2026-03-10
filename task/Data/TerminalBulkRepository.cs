using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using task.Entities;

namespace task.Data;

public interface ITerminalBulkRepository
{
    /// <summary>
    /// Очистить таблицу терминалов от всех данных, а также сбросить счётчик идентификаторов
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>Количество удалённых строк</returns>
    public Task<int> Truncate(CancellationToken cancellationToken);

    public Task BulkInsert(List<Office> offices, CancellationToken cancellationToken);
}

public sealed class TerminalBulkRepository : ITerminalBulkRepository
{
    private readonly DellinDictionaryDbContext _db;

    public TerminalBulkRepository(DellinDictionaryDbContext db)
    {
        _db = db;
    }

    public async Task BulkInsert(List<Office> offices, CancellationToken cancellationToken)
    {
        await _db.BulkInsertAsync(offices, new BulkConfig { }, cancellationToken: cancellationToken);
        await _db.SaveChangesAsync();
    }

    public async Task<int> Truncate(CancellationToken cancellationToken)
    {
        var rawsCount = await _db.Offices.CountAsync(cancellationToken);
        await _db.Database
            .ExecuteSqlRawAsync("TRUNCATE TABLE offices RESTART IDENTITY CASCADE", cancellationToken);
        return rawsCount;
    }
}
