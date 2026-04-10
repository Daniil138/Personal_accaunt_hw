namespace PersonalAccount.Common.Core;

/// <summary>
/// Настройки для Console проекта
/// </summary>
public class ConsoleOptions
{
    /// <summary>
    /// Секция в конфигурации
    /// </summary>
    public const string SectionName = "ConsoleOptions";

    /// <summary>
    /// Строка подключения к MSSQL
    /// </summary>
    public string? MSSQLConnection { get; set; }

    /// <summary>
    /// Строка подключения к PostgreSQL
    /// </summary>
    public string? PostgreConnection { get; set; }
}
