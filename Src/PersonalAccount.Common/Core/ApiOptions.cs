namespace PersonalAccount.Common.Core;

/// <summary>
/// Настройки для API проекта
/// </summary>
public class ApiOptions
{
    /// <summary>
    /// Секция в конфигурации
    /// </summary>
    public const string SectionName = "ApiOptions";

    /// <summary>
    /// Строка подключения к PostgreSQL
    /// </summary>
    public string? PostgreConnection { get; set; }

    /// <summary>
    /// Строка подключения к MSSQL
    /// </summary>
    public string? MSSQLConnection { get; set; }
}
