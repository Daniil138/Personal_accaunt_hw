using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using PersonalAccount.Domain.Models;

namespace PersonalAccount.Web.Models;

public class BranchSettingsModel
{
    // Атрибут ValidateNever отключает проверку этого поля при отправке формы
    [ValidateNever]
    public List<BranchModel> Branches { get; set; } = new();

    public BranchModel? Branch { get; set; }
}