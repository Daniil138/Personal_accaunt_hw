using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using PersonalAccount.Common.Core;
using PersonalAccount.Data;
using PersonalAccount.Domain.Models.Dto;

namespace PersonalAccount.Api.Logics;

/// <summary>
/// Реализация интерфейса <see cref="IEntityExtractor"/>.
/// Выполняет поиск новых сущностей через LEFT JOIN между journal и справочниками.
/// </summary>
public class EntityExtractor : IEntityExtractor
{
    private readonly PersonalAccountContext _context;

    public EntityExtractor(PersonalAccountContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<NewEmployeeDto>> FindNewEmployeesAsync(Guid companyId, CancellationToken token)
    {
        var connection = _context.Database.GetDbConnection();
        // TODO: LEFT JOIN journal j ON e.external_id = j.emploeeid WHERE e.id IS NULL AND j.company_id = {companyId}
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<NewCategoryDto>> FindNewCategoriesAsync(Guid companyId, CancellationToken token)
    {
        var connection = _context.Database.GetDbConnection();
        // TODO: LEFT JOIN journal j ON c.external_id = j.categoryid WHERE c.id IS NULL AND j.company_id = {companyId}
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<NewNomenclatureDto>> FindNewNomenclaturesAsync(Guid companyId, CancellationToken token)
    {
        var connection = _context.Database.GetDbConnection();
        // TODO: LEFT JOIN journal j ON n.external_id = j.productid WHERE n.id IS NULL AND j.company_id = {companyId}
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public async Task<IEnumerable<NewTransactionDto>> FindNewTransactionsAsync(Guid branchId, CancellationToken token)
    {
        var connection = _context.Database.GetDbConnection();
        // TODO: LEFT JOIN journal j ON t.external_id = j.transnumber WHERE t.id IS NULL AND j.branch_id = {branchId}
        throw new NotImplementedException();
    }
}
