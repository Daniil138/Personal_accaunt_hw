using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PersonalAccount.Common.Core;
using PersonalAccount.Data.Logics;

namespace PersonalAccount.Data.Extensions;

/// <summary>
/// Регистрация сервисов модуля в DI
/// </summary>
public static class RegistryExtension
{
    /// <summary>
    /// Зарегистрировать в контейнере сервисы модуля PersonalAccount.Data
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <param name="apiOptions"></param>
    /// <returns></returns>
    public static IServiceCollection RegistryPersonalAccountData
    (
        this IServiceCollection services,
        IConfiguration configuration,
        ApiOptions apiOptions
    )
    {
        services.AddSingleton<ICompanySettingsRepository, CompanySettingsRepository>();

        // Используем строку подключения из ApiOptions
        var connectionString = apiOptions.PostgreConnection 
            ?? throw new InvalidOperationException("PostgreConnection not configured");

        services.AddDbContext<PersonalAccountContext>(
            x => x.UseNpgsql(connectionString)
        );

        // Регистрируем репозитории
        services.AddScoped<IJournalRowRepository, JournalRowRepository>();
        services.AddScoped<IJournalRowBulkRepository, JournalRowBulkRepository>();

        // Регистрируем IOptions для использования в сервисах
        services.AddSingleton(apiOptions);

        return services;
    }
}
