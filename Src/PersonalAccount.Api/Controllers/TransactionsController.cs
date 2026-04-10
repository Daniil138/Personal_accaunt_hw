using Microsoft.AspNetCore.Mvc;
using PersonalAccount.Api.Logics;
using PersonalAccount.Common.Core;
using PersonalAccount.Domain.Models;
using PersonalAccount.Domain.Models.Dto;

namespace PersonalAccount.Api.Controllers;

/// <summary>
/// Контроллер для работы с транзакциями
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly ILoadingService _loadingService;

    public TransactionsController(ILoadingService loadingService)
    {
        _loadingService = loadingService;
    }

    /// <summary>
    /// POST /api/transactions
    /// Передача списка транзакций от клиентского приложения
    /// </summary>
    /// <param name="request">Запрос с данными транзакций</param>
    /// <param name="token">Cancellation token</param>
    /// <returns>Результат выполнения</returns>
    [HttpPost]
    public async Task<IActionResult> Push([FromBody] TransactionsPushRequest request, CancellationToken token)
    {
        if (request?.Transactions == null || !request.Transactions.Any())
        {
            return BadRequest("Список транзакций пуст");
        }

        var company = new CompanyModel { Id = request.CompanyId };
        var result = await _loadingService.PushAsync(company, request.Transactions, token);

        return result ? Ok(new { success = true, count = request.Transactions.Count() }) 
                      : BadRequest(new { success = false, message = "Не удалось сохранить транзакции" });
    }
}

/// <summary>
/// Запрос на передачу транзакций
/// </summary>
public class TransactionsPushRequest
{
    /// <summary>
    /// Идентификатор компании
    /// </summary>
    public Guid CompanyId { get; set; }

    /// <summary>
    /// Список транзакций
    /// </summary>
    public IEnumerable<JournalRowDto> Transactions { get; set; } = Enumerable.Empty<JournalRowDto>();
}