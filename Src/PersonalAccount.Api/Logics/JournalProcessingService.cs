using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PersonalAccount.Common.Core;
using PersonalAccount.Data;
using PersonalAccount.Domain.Models;

namespace PersonalAccount.Api.Logics;

/// <summary>
/// Реализация интерфейса <see cref="IJournalProcessingService"/>.
/// Выполняет полную раскладку данных из плоской таблицы journal в нормализованные таблицы.
/// </summary>
public class JournalProcessingService : IJournalProcessingService
{
    private readonly PersonalAccountContext _context;
    private readonly IEntityExtractor _extractor;
    private readonly INormalizedWriteRepository _writer;
    private readonly ILogger<JournalProcessingService> _logger;

    public JournalProcessingService(
        PersonalAccountContext context,
        IEntityExtractor extractor,
        INormalizedWriteRepository writer,
        ILogger<JournalProcessingService> logger)
    {
        _context = context;
        _extractor = extractor;
        _writer = writer;
        _logger = logger;
    }

    /// <inheritdoc/>
    public async Task<JournalProcessingResult> ProcessBranchAsync(Guid branchId, CancellationToken token)
    {
        var result = new JournalProcessingResult { BranchId = branchId, IsSuccess = true };
        var connection = _context.Database.GetDbConnection();

        try
        {
            // 1. Получаем company_id через филиал
            var branch = await _context.Branches.FirstOrDefaultAsync(b => b.Id == branchId, token);
            if (branch == null)
            {
                result.IsSuccess = false;
                result.ErrorMessage = $"Филиал {branchId} не найден.";
                return result;
            }

            var companyId = branch.CompanyId;

            // 2. Извлекаем и сохраняем новых сотрудников
            var newEmployees = await _extractor.FindNewEmployeesAsync(companyId, token);
            if (newEmployees.Any())
            {
                result.EmployeesCreated = await _writer.SaveEmployeesAsync(connection, newEmployees, token);
            }

            // 3. Извлекаем и сохраняем новые категории
            var newCategories = await _extractor.FindNewCategoriesAsync(companyId, token);
            if (newCategories.Any())
            {
                result.CategoriesCreated = await _writer.SaveCategoriesAsync(connection, newCategories, token);
            }

            // 4. Извлекаем и сохраняем новую номенклатуру
            var newNomenclatures = await _extractor.FindNewNomenclaturesAsync(companyId, token);
            if (newNomenclatures.Any())
            {
                result.NomenclaturesCreated = await _writer.SaveNomenclaturesAsync(connection, newNomenclatures, token);
            }

            // 5. Извлекаем и сохраняем новые транзакции
            var newTransactions = await _extractor.FindNewTransactionsAsync(branchId, token);
            if (newTransactions.Any())
            {
                result.TransactionsCreated = await _writer.SaveTransactionsAsync(connection, newTransactions, token);
            }
        }
        catch (Exception ex)
        {
            result.IsSuccess = false;
            result.ErrorMessage = ex.Message;
            _logger.LogError(ex, "Ошибка при обработке журнала для филиала {BranchId}", branchId);
        }

        return result;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<JournalProcessingResult>> ProcessAllBranchesAsync(CancellationToken token)
    {
        var results = new List<JournalProcessingResult>();
        var branches = await _context.Branches.ToListAsync(token);

        foreach (var branch in branches)
        {
            var result = await ProcessBranchAsync(branch.Id, token);
            results.Add(result);
        }

        return results;
    }
}
