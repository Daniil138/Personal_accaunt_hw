using System;
using PersonalAccount.Common.Core;
using PersonalAccount.Data.Logics;
using PersonalAccount.Domain.Models;
using PersonalAccount.Domain.Models.Dto;

namespace PersonalAccount.Api.Logics;

public class LoadingService : ILoadingService
{
    private readonly ICompanySettingsRepository _settingReposity;
    private readonly IJournalRowBulkRepository _journalRowBulkRepository;
  
    public LoadingService(
        ICompanySettingsRepository settingsRepository,
        IJournalRowBulkRepository journalRowBulkRepository)
    {
        _settingReposity = settingsRepository;
        _journalRowBulkRepository = journalRowBulkRepository;
    }

    public bool Push(CompanyModel company, IEnumerable<JournalRowDto> transactions, CancellationToken token)
    {
        // 1 Получаем настройки
        var settings =  _settingReposity.LoadAsync( company, token ).Result
                        ?? new LoadingSettingsModel()
                        {
                            Owner = company, StartPosition = 1, BatchSize = 1000
                        };

        var firstTransaction = transactions.FirstOrDefault();
        if(firstTransaction is null) return false;
        
        // Отбрасываем лишние (старые) записи
        var innerTransactions = transactions.Where(x => x.Code >= settings.StartPosition).ToList();

        if (!innerTransactions.Any())
        {
            Console.WriteLine("Новых транзакций для загрузки нет");
            return true;
        }

        // Сохраняем в PostgreSQL через скоростной репозиторий (BulkInsert)
        _journalRowBulkRepository.BulkSaveAsync(company, innerTransactions, token).Wait(token);
        
        // Обновляем настройки
        var lastCode = innerTransactions.OrderByDescending(x => x.Code).First().Code;
        settings.StartPosition = lastCode + 1;
        settings.Owner = company; // Устанавливаем владельца
        var task = Task.Run( () =>  _settingReposity.SaveAsync( settings , token), token);
        Task.WaitAll( task );
    
        return true;
    }


    public async Task<bool> PushAsync(CompanyModel company, IEnumerable<JournalRowDto> transactions, CancellationToken token)
        => await Task.Run( () => Push( company, transactions, token), token);
}
