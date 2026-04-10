using Microsoft.EntityFrameworkCore;
using PersonalAccount.Domain.Models;
using PersonalAccount.Domain.Models.Dto;
using System.Linq;

namespace PersonalAccount.Data.Logics;

/// <summary>
/// Репозиторий для работы с журналом транзакций в PostgreSQL
/// </summary>
public interface IJournalRowRepository
{
    /// <summary>
    /// Сохранить список транзакций
    /// </summary>
    Task<bool> SaveAsync(CompanyModel company, IEnumerable<JournalRowDto> transactions, CancellationToken token);
}

public class JournalRowRepository : IJournalRowRepository
{
    private readonly PersonalAccountContext _context;

    public JournalRowRepository(PersonalAccountContext context)
    {
        _context = context;
    }

    public async Task<bool> SaveAsync(CompanyModel company, IEnumerable<JournalRowDto> transactions, CancellationToken token)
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
            // Конвертируем в UTC для PostgreSQL
            Period = DateTime.SpecifyKind(t.Period, DateTimeKind.Utc),
            Quantity = t.Quantity,
            Price = t.Price,
            Discount = t.Discount,
            CompanyId = company.Id,
            CreatedAt = DateTime.UtcNow // Уже в UTC
        }).ToList();

        foreach (var row in journalRows)
        {
            var existing = await _context.JournalRows
                .FirstOrDefaultAsync(j => j.Code == row.Code && j.CompanyId == row.CompanyId, token);

            if (existing != null)
            {
                // Обновляем существующую запись
                existing.TypeCode = row.TypeCode;
                existing.ReceiptNumber = row.ReceiptNumber;
                existing.ProductCode = row.ProductCode;
                existing.NomenclatureName = row.NomenclatureName;
                existing.CategoryCode = row.CategoryCode;
                existing.CategoryName = row.CategoryName;
                existing.EmploeeCode = row.EmploeeCode;
                existing.EmploeeName = row.EmploeeName;
                existing.Period = row.Period;
                existing.Quantity = row.Quantity;
                existing.Price = row.Price;
                existing.Discount = row.Discount;
            }
            else
            {
                _context.JournalRows.Add(row);
            }
        }

        await _context.SaveChangesAsync(token);

        return true;
    }
}
