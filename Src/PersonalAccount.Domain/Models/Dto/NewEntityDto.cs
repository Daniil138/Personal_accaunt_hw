using PersonalAccount.Domain.Core;

namespace PersonalAccount.Domain.Models.Dto;

/// <summary>
/// DTO для нового сотрудника, извлеченного из журнала.
/// </summary>
public class NewEmployeeDto : IDto
{
    /// <summary>
    /// Внешний идентификатор из журнала (emploeeid).
    /// </summary>
    public long ExternalId { get; set; }

    /// <summary>
    /// Наименование сотрудника.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Уникальный код организации.
    /// </summary>
    public Guid CompanyId { get; set; }
}

/// <summary>
/// DTO для новой категории (группы), извлеченной из журнала.
/// </summary>
public class NewCategoryDto : IDto
{
    /// <summary>
    /// Внешний идентификатор из журнала (categoryid).
    /// </summary>
    public long ExternalId { get; set; }

    /// <summary>
    /// Наименование категории.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Уникальный код организации.
    /// </summary>
    public Guid CompanyId { get; set; }
}

/// <summary>
/// DTO для новой номенклатуры, извлеченной из журнала.
/// </summary>
public class NewNomenclatureDto : IDto
{
    /// <summary>
    /// Внешний идентификатор из журнала (productid).
    /// </summary>
    public long ExternalId { get; set; }

    /// <summary>
    /// Наименование номенклатуры.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Внешний идентификатор категории (categoryid).
    /// </summary>
    public long CategoryExternalId { get; set; }

    /// <summary>
    /// Уникальный код организации.
    /// </summary>
    public Guid CompanyId { get; set; }
}

/// <summary>
/// DTO для новой транзакции, извлеченной из журнала.
/// </summary>
public class NewTransactionDto : IDto
{
    /// <summary>
    /// Внешний идентификатор транзакции из журнала (transnumber).
    /// </summary>
    public long ExternalId { get; set; }

    /// <summary>
    /// Тип транзакции (transtype).
    /// </summary>
    public long TransactionType { get; set; }

    /// <summary>
    /// Номер чека (receiptn).
    /// </summary>
    public long ReceiptNumber { get; set; }

    /// <summary>
    /// Уникальный код филиала.
    /// </summary>
    public Guid BranchId { get; set; }

    /// <summary>
    /// Внешний идентификатор номенклатуры (productid).
    /// </summary>
    public long? NomenclatureExternalId { get; set; }

    /// <summary>
    /// Внешний идентификатор сотрудника (emploeeid).
    /// </summary>
    public long? EmployeeExternalId { get; set; }

    /// <summary>
    /// Дата/время транзакции.
    /// </summary>
    public DateTime Period { get; set; }

    /// <summary>
    /// Количество.
    /// </summary>
    public double Quantity { get; set; }

    /// <summary>
    /// Цена.
    /// </summary>
    public double Price { get; set; }

    /// <summary>
    /// Сумма скидки.
    /// </summary>
    public double Discount { get; set; }
}
