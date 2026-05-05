using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PersonalAccount.Common.Core;
using PersonalAccount.Domain.Models;

namespace PersonalAccount.Api.Logics;

/// <summary>
/// Фоновый сервис для постоянной раскладки данных из плоской таблицы journal в нормализованные таблицы.
/// </summary>
public class BackgroundJournalService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BackgroundJournalService> _logger;

    public BackgroundJournalService(
        IServiceProvider serviceProvider,
        ILogger<BackgroundJournalService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Фоновый сервис раскладки журнала запущен.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<IJournalProcessingService>();

                var results = await processor.ProcessAllBranchesAsync(stoppingToken);

                foreach (var result in results)
                {
                    if (result.IsSuccess)
                    {
                        _logger.LogInformation(
                            "Филиал {BranchId}: сотрудников +{Emp}, категорий +{Cat}, номенклатуры +{Nom}, транзакций +{Trn}",
                            result.BranchId,
                            result.EmployeesCreated,
                            result.CategoriesCreated,
                            result.NomenclaturesCreated,
                            result.TransactionsCreated);
                    }
                    else
                    {
                        _logger.LogError(
                            "Филиал {BranchId}: ошибка обработки — {Error}",
                            result.BranchId,
                            result.ErrorMessage);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при выполнении фоновой раскладки журнала.");
            }

            // Интервал между запусками — 30 секунд
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }

        _logger.LogInformation("Фоновый сервис раскладки журнала остановлен.");
    }
}
