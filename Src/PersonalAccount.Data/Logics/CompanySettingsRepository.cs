using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PersonalAccount.Common.Core;
using PersonalAccount.Data.Models;
using PersonalAccount.Domain.Models;

namespace PersonalAccount.Data.Logics;

/// <summary>
/// Реализация интерфейса <see cref="ICompanySettingsRepository"/>
/// </summary>
public class CompanySettingsRepository : ICompanySettingsRepository
{
    // Контекст для работы с базой данных
    private readonly PersonalAccountContext _context;

    /// <summary>
    /// Создать обхект типа <see cref="CompanySettingsRepository"/>
    /// </summary>
    /// <param name="context"> Контекст для работы с базой данных </param>
    public CompanySettingsRepository(PersonalAccountContext context) => _context = context;


    /// <summary>
    /// Загрузить настройки
    /// </summary>
    /// <param name="company"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<LoadingSettingsModel?> LoadAsync(CompanyModel company, CancellationToken token)
    {
        var item = await _context.Companies.FirstOrDefaultAsync(x => x.Id == company.Id, token);
        
        // Если компания не найдена - возвращаем null
        if (item == null)
            return null;
            
        // Если настройки не установлены - возвращаем null
        if (string.IsNullOrEmpty(item.LoadOptions))
            return null;

        var result = JsonSerializer.Deserialize<LoadingSettingsModel>(item.LoadOptions);
        return result;
    }

    /// <summary>
    /// Сохранить настройки
    /// </summary>
    /// <param name="setting"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task SaveAsync(LoadingSettingsModel setting, CancellationToken token)
    {
        var companyId = setting.Owner?.Id ?? throw new InvalidDataException("Невозможно сохранить настройки т.к. нет информации об организации!");
        
        var company = await _context.Companies.FirstOrDefaultAsync(x => x.Id == companyId, token);
        
        if (company == null)
        {
            // Создаём новую компанию
            company = new Company { Id = companyId };
            _context.Companies.Add(company);
        }

        var text = JsonSerializer.Serialize(setting);
        company.LoadOptions = text;
        await _context.SaveChangesAsync(token);
   }
}
