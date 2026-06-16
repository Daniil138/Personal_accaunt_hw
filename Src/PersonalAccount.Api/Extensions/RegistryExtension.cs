using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PersonalAccount.Api.Logics;
using PersonalAccount.Common.Core;
using PersonalAccount.Domain.Models.Dto;

namespace PersonalAccount.Api.Extensions;

/// <summary>
/// Регистрация сервисов модуля в DI
/// </summary>
public static class RegistryExtension
{
    /// <summary>
    /// Зарегистрировать в контейнере сервисы модуля PersonalAccount.Api
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection RegistryPersonalAccountApi
    (
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddScoped< IRevenueReportService, RevenueReportService>();
        services.AddScoped< ISalesReportService, SalesReportService>();
        services.AddScoped< IWorkScheduleReportService, WorkScheduleReportService>();
        services.AddScoped< IServerRepository<JournalRowDto> , JournalWriteRepository >();
        services.AddScoped< ILoadingFromClientService, LoadingFromClientService>();

        // Регистрация сервисов для раскладки журнала
        services.AddScoped<IEntityExtractor, EntityExtractor>();
        services.AddScoped<INormalizedWriteRepository, NormalizedWriteRepository>();
        services.AddScoped<IJournalProcessingService, JournalProcessingService>();

        // Фоновый сервис раскладки журнала
        services.AddHostedService<BackgroundJournalService>();

        return services;
    }
}
