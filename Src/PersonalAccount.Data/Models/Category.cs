using System;
using System.Collections.Generic;

namespace PersonalAccount.Data.Models;

public partial class Category
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public Guid? CompanyId { get; set; }

    /// <summary>
    /// Внешний идентификатор из клиентской системы (int).
    /// </summary>
    public long? ExternalId { get; set; }

    public virtual Company? Company { get; set; }

    public virtual ICollection<Nomenclature> Nomenclatures { get; set; } = new List<Nomenclature>();
}
