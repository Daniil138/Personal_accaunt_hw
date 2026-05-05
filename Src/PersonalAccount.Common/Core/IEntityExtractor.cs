using PersonalAccount.Domain.Models.Dto;

namespace PersonalAccount.Common.Core;

/// <summary>
/// Интерфейс для поиска и выделения новых сущностей из журнала через LEFT JOIN.
/// </summary>
public interface IEntityExtractor
{
    /// <summary>
    /// Найти новых сотрудников в журнале, которых еще нет в справочнике emploees.
    /// Использует LEFT JOIN между journal и emploees по external_id.
    /// </summary>
    /// <param name="companyId">Уникальный код организации.</param>
    /// <returns>Список уникальных сотрудников из журнала.</returns>
    Task<IEnumerable<NewEmployeeDto>> FindNewEmployeesAsync(Guid companyId, CancellationToken token);

    /// <summary>
    /// Найти новые категории (группы) в журнале, которых еще нет в справочнике categories.
    /// Использует LEFT JOIN между journal и categories по external_id.
    /// </summary>
    /// <param name="companyId">Уникальный код организации.</param>
    /// <returns>Список уникальных категорий из журнала.</returns>
    Task<IEnumerable<NewCategoryDto>> FindNewCategoriesAsync(Guid companyId, CancellationToken token);

    /// <summary>
    /// Найти новую номенклатуру в журнале, которой еще нет в справочнике nomenclatures.
    /// Использует LEFT JOIN между journal и nomenclatures по external_id.
    /// </summary>
    /// <param name="companyId">Уникальный код организации.</param>
    /// <returns>Список уникальной номенклатуры из журнала.</returns>
    Task<IEnumerable<NewNomenclatureDto>> FindNewNomenclaturesAsync(Guid companyId, CancellationToken token);

    /// <summary>
    /// Найти новые транзакции в журнале, которых еще нет в таблице transactions.
    /// Использует LEFT JOIN между journal и transactions по external_id (transnumber).
    /// </summary>
    /// <param name="branchId">Уникальный код филиала.</param>
    /// <returns>Список новых транзакций из журнала.</returns>
    Task<IEnumerable<NewTransactionDto>> FindNewTransactionsAsync(Guid branchId, CancellationToken token);
}
