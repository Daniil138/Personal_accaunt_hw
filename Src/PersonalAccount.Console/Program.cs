using System.Data;
using System.Net.Http;
using System.Net.Http.Json;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using PersonalAccount.Common.Core;
using PersonalAccount.Console.Logics;
using PersonalAccount.Domain;
using PersonalAccount.Domain.Models;
using PersonalAccount.Domain.Models.Dto;

// Настройка конфигурации
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// Регистрация IOptions в DI
var services = new ServiceCollection();
services.Configure<ConsoleOptions>(configuration.GetSection(ConsoleOptions.SectionName));

// Получение настроек
var consoleOptions = configuration.GetSection(ConsoleOptions.SectionName).Get<ConsoleOptions>()
    ?? throw new InvalidOperationException("ConsoleOptions not configured");

Console.WriteLine($"MSSQL Connection: {consoleOptions.MSSQLConnection}");
Console.WriteLine($"PostgreSQL Connection: {consoleOptions.PostgreConnection}");

// Лого
CurrentApplication.ShowLogo();

// Загрузка данных из MSSQL и передача в API
await LoadAndPushDataAsync(consoleOptions);

// Пауза
while (true)
{
    await Task.Delay(TimeSpan.FromHours(1));
}

/// <summary>
/// Загрузить данные из MSSQL и отправить в API
/// </summary>
async Task LoadAndPushDataAsync(ConsoleOptions options)
{
    // Используем существующую компанию из PostgreSQL
    var companyId = Guid.Parse("14e54725-0efc-42b8-a27d-a84f9a7257c5");
    const string apiUrl = "http://localhost:8000/api/transactions";

    Console.WriteLine("Начало загрузки данных из MSSQL...");
    
    // Создаем подключение к MSSQL
    using var mssqlConnection = new SqlConnection(options.MSSQLConnection);
    await mssqlConnection.OpenAsync();
    Console.WriteLine("Подключение к MSSQL установлено");
    
    // Создаем репозиторий для загрузки данных
    var journalRepository = new JournalRepository();
    var settings = new LoadingSettingsModel
    {
        Owner = new CompanyModel { Id = companyId },
        StartPosition = 1,
        BatchSize = 1000
    };
    
    // Создаем один HttpClient для всех запросов
    using var httpClient = new HttpClient { BaseAddress = new Uri(apiUrl) };
    httpClient.Timeout = TimeSpan.FromMinutes(10);
    
    // Загружаем данные батчами
    var totalLoaded = 0;
    while (true)
    {
        var transactions = await journalRepository.GetRows(mssqlConnection, settings);
        var transactionList = transactions.ToList();
        
        if (!transactionList.Any())
        {
            Console.WriteLine("Данные закончились");
            break;
        }
        
        totalLoaded += transactionList.Count;
        Console.WriteLine($"Загружено {transactionList.Count} записей (всего: {totalLoaded})");
        
        // Отправляем данные в API
        try
        {
            var request = new
            {
                companyId = companyId,
                transactions = transactionList
            };
            
            var response = await httpClient.PostAsJsonAsync("", request);
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Успешно отправлено {transactionList.Count} записей в API");
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Ошибка отправки в API: {response.StatusCode} - {errorContent}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при отправке в API: {ex.Message}");
        }
        
        // Обновляем позицию для следующего батча
        var lastCode = transactionList.Max(t => t.Code);
        settings.StartPosition = lastCode + 1;
        
        // Небольшая пауза между батчами
        await Task.Delay(100);
    }
    
    Console.WriteLine($"Загрузка завершена. Всего загружено: {totalLoaded} записей");
}

