using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PersonalAccount.Domain.Models;

/// <summary>
/// Запись в журнале транзакций (PostgreSQL)
/// </summary>
[Table("journal_rows")]
public class JournalRow
{
    /// <summary>
    /// Уникальный идентификатор записи (PK)
    /// </summary>
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public long Id { get; set; }

    /// <summary>
    /// Уникальный код транзакции.
    /// </summary>
    [Column("code")]
    public long Code { get; set; }

    /// <summary>
    /// Уникальный код типа транзакции.
    /// </summary>
    [Column("type_code")]
    public long TypeCode { get; set; }

    /// <summary>
    /// Номер чека.
    /// </summary>
    [Column("receipt_number")]
    public long ReceiptNumber { get; set; }

    /// <summary>
    /// Уникальный код продукта.
    /// </summary>
    [Column("product_code")]
    public long? ProductCode { get; set; }

    /// <summary>
    /// Наименование номенклатуры.
    /// </summary>
    [Column("nomenclature_name")]
    public string? NomenclatureName { get; set; }

    /// <summary>
    /// Уникальный код категории продуктов.
    /// </summary>
    [Column("category_code")]
    public long? CategoryCode { get; set; }

    /// <summary>
    /// Наименование категории.
    /// </summary>
    [Column("category_name")]
    public string? CategoryName { get; set; }

    /// <summary>
    /// Код сотрудника.
    /// </summary>
    [Column("emploee_code")]
    public long? EmploeeCode { get; set; }

    /// <summary>
    /// ФИО сотрудника.
    /// </summary>
    [Column("emploee_name")]
    public string? EmploeeName { get; set; }

    /// <summary>
    /// Дата время транзакции.
    /// </summary>
    [Column("period")]
    public DateTime Period { get; set; }

    /// <summary>
    /// Количество.
    /// </summary>
    [Column("quantity")]
    public double Quantity { get; set; }

    /// <summary>
    /// Цена.
    /// </summary>
    [Column("price")]
    public double Price { get; set; }

    /// <summary>
    /// Сумма скидки.
    /// </summary>
    [Column("discount")]
    public double Discount { get; set; }

    /// <summary>
    /// Идентификатор организации (FK)
    /// </summary>
    [Column("company_id")]
    public Guid CompanyId { get; set; }

    /// <summary>
    /// Дата создания записи.
    /// </summary>
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
