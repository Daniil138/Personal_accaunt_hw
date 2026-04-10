
using Microsoft.EntityFrameworkCore;
using PersonalAccount.Domain.Models;
using PersonalAccount.Domain.Models.Dto;

namespace PersonalAccount.Data.Logics;

/// <summary>
/// Репозиторий для скоростной вставки журнала транзакций в PostgreSQL
/// </summary>
public interface IJournalRowBulkRepository
{
    /// <summary>
    /// Сохранить список транзакций (скоростная вставка)
    /// </summary>
    Task<bool> BulkSaveAsync(CompanyModel company, IEnumerable<JournalRowDto> transactions, CancellationToken token);
}

public class JournalRowBulkRepository : IJournalRowBulkRepository
{
    private readonly PersonalAccountContext _context;

    public JournalRowBulkRepository(PersonalAccountContext context)
    {
        _context = context;
    }

    public async Task<bool> BulkSaveAsync(CompanyModel company, IEnumerable<JournalRowDto> transactions, CancellationToken token)
    {
        var journalRows = transactions.Select(t => new JournalRow
        {
            Code = t.Code,
            TypeCode = t.TypeCode,
            ReceiptNumber = t.ReceiptNumber,
            ProductCode = t.ProductCode,
            NomenclatureName = t.NomenclatureName,
            CategoryCode = t.CategoryCode,
            CategoryName = t.CategoryName,
            EmploeeCode = t.EmploeeCode,
            EmploeeName = t.EmploeeName,
            Period = DateTime.SpecifyKind(t.Period, DateTimeKind.Utc),
            Quantity = t.Quantity,
            Price = t.Price,
            Discount = t.Discount,
            CompanyId = company.Id,
            CreatedAt = DateTime.UtcNow
        }).ToList();

        if (!journalRows.Any())
            return true;

        // Используем пакетную вставку для скорости
        // PostgreSQL отправляет данные пакетами, что обеспечивает высокую производительность
        await _context.JournalRows.AddRangeAsync(journalRows, token);
        await _context.SaveChangesAsync(token);

        return true;
    }
}
