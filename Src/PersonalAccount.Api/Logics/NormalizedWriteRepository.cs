using System.Data.Common;
using PersonalAccount.Common.Core;
using PersonalAccount.Domain.Models.Dto;

namespace PersonalAccount.Api.Logics;

/// <summary>
/// Реализация интерфейса <see cref="INormalizedWriteRepository"/>.
/// Выполняет запись нормализованных данных в справочники и таблицу transactions.
/// </summary>
public class NormalizedWriteRepository : INormalizedWriteRepository
{
    /// <inheritdoc/>
    public async Task<int> SaveEmployeesAsync(DbConnection connection, IEnumerable<NewEmployeeDto> employees, CancellationToken token)
    {
        // TODO: INSERT INTO emploees (id, name, company_id, external_id) VALUES ...
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public async Task<int> SaveCategoriesAsync(DbConnection connection, IEnumerable<NewCategoryDto> categories, CancellationToken token)
    {
        // TODO: INSERT INTO categories (id, name, company_id, external_id) VALUES ...
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public async Task<int> SaveNomenclaturesAsync(DbConnection connection, IEnumerable<NewNomenclatureDto> nomenclatures, CancellationToken token)
    {
        // TODO: INSERT INTO nomenclatures (id, name, category_id, external_id) VALUES ...
        throw new NotImplementedException();
    }

    /// <inheritdoc/>
    public async Task<int> SaveTransactionsAsync(DbConnection connection, IEnumerable<NewTransactionDto> transactions, CancellationToken token)
    {
        // TODO: INSERT INTO transactions (id, branch_id, external_id, transaction_type, emloee_id, nomenclature_id, price, quantity, discount, change_period) VALUES ...
        throw new NotImplementedException();
    }
}
