using PersonalAccount.Domain.Models;

namespace PersonalAccount.Common.Core;

/// <summary>
/// Интерфейс фонового сервиса для раскладки данных из плоской таблицы journal в нормализованные таблицы.
/// </summary>
public interface IJournalProcessingService
{
    /// <summary>
    /// Выполнить полную обработку журнала для указанного филиала:
    /// 1. Извлечь новых сотрудников и записать в emploees.
    /// 2. Извлечь новые категории и записать в categories.
    /// 3. Извлечь новую номенклатуру и записать в nomenclatures.
    /// 4. Сформировать основную таблицу transactions.
    /// </summary>
    /// <param name="branchId">Уникальный код филиала.</param>
    /// <param name="token">Токен отмены.</param>
    /// <returns>Результат обработки.</returns>
    Task<JournalProcessingResult> ProcessBranchAsync(Guid branchId, CancellationToken token);

    /// <summary>
    /// Выполнить обработку журнала для всех филиалов.
    /// </summary>
    /// <param name="token">Токен отмены.</param>
    /// <returns>Список результатов по каждому филиалу.</returns>
    Task<IEnumerable<JournalProcessingResult>> ProcessAllBranchesAsync(CancellationToken token);
}
