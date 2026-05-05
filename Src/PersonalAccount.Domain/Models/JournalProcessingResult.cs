namespace PersonalAccount.Domain.Models;

/// <summary>
/// Результат обработки плоской таблицы journal для одного филиала.
/// </summary>
public class JournalProcessingResult
{
    /// <summary>
    /// Уникальный код филиала.
    /// </summary>
    public Guid BranchId { get; set; }

    /// <summary>
    /// Количество новых сотрудников, добавленных в справочник.
    /// </summary>
    public int EmployeesCreated { get; set; }

    /// <summary>
    /// Количество новых категорий, добавленных в справочник.
    /// </summary>
    public int CategoriesCreated { get; set; }

    /// <summary>
    /// Количество новой номенклатуры, добавленной в справочник.
    /// </summary>
    public int NomenclaturesCreated { get; set; }

    /// <summary>
    /// Количество транзакций, сформированных в таблице transactions.
    /// </summary>
    public int TransactionsCreated { get; set; }

    /// <summary>
    /// Признак успешного выполнения.
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// Сообщение об ошибке (если есть).
    /// </summary>
    public string? ErrorMessage { get; set; }
}
