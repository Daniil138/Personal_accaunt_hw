using System.Data.Common;
using PersonalAccount.Domain.Core;
using PersonalAccount.Domain.Models.Dto;

namespace PersonalAccount.Common.Core;

/// <summary>
/// Интерфейс репозитория для записи нормализованных данных из журнала.
/// </summary>
public interface INormalizedWriteRepository : IHandler<JournalRowDto>
{
    /// <summary>
    /// Сохранить новых сотрудников в справочник emploees.
    /// </summary>
    /// <param name="connection">Соединение с БД.</param>
    /// <param name="employees">Список новых сотрудников.</param>
    /// <returns>Количество записанных строк.</returns>
    Task<int> SaveEmployeesAsync(DbConnection connection, IEnumerable<NewEmployeeDto> employees, CancellationToken token);

    /// <summary>
    /// Сохранить новые категории в справочник categories.
    /// </summary>
    /// <param name="connection">Соединение с БД.</param>
    /// <param name="categories">Список новых категорий.</param>
    /// <returns>Количество записанных строк.</returns>
    Task<int> SaveCategoriesAsync(DbConnection connection, IEnumerable<NewCategoryDto> categories, CancellationToken token);

    /// <summary>
    /// Сохранить новую номенклатуру в справочник nomenclatures.
    /// </summary>
    /// <param name="connection">Соединение с БД.</param>
    /// <param name="nomenclatures">Список новой номенклатуры.</param>
    /// <returns>Количество записанных строк.</returns>
    Task<int> SaveNomenclaturesAsync(DbConnection connection, IEnumerable<NewNomenclatureDto> nomenclatures, CancellationToken token);

    /// <summary>
    /// Сформировать и сохранить транзакции в таблицу transactions.
    /// </summary>
    /// <param name="connection">Соединение с БД.</param>
    /// <param name="transactions">Список новых транзакций.</param>
    /// <returns>Количество записанных строк.</returns>
    Task<int> SaveTransactionsAsync(DbConnection connection, IEnumerable<NewTransactionDto> transactions, CancellationToken token);
}
