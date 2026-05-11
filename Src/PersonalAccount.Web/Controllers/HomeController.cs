using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalAccount.Common.Core;
using PersonalAccount.Data;
using PersonalAccount.Domain.Models;
using PersonalAccount.Web.Models;

namespace PersonalAccount.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICompanySettingsRepository _settingsRepository;
    private readonly PersonalAccountContext _context;

    public HomeController(
        ICompanySettingsRepository settingsRepository,
        PersonalAccountContext context)
    {
        _settingsRepository = settingsRepository;
        _context = context;
    }

    private List<BranchModel> LoadBranches()
    {
        return _context.Branches
            .Include(b => b.Company)
            .Select(b => new BranchModel
            {
                Id = b.Id,
                Name = b.Name ?? string.Empty,
                Owner = new CompanyModel
                {
                    Id       = b.Company.Id,
                    Name     = b.Company.Name    ?? string.Empty,
                    INN      = b.Company.Inn     ?? string.Empty,
                    Address  = b.Company.Address ?? string.Empty
                }
            })
            .ToList();
    }

    private BranchModel? FindBranch(Guid branchId)
    {
        var entity = _context.Branches
            .Include(b => b.Company)
            .FirstOrDefault(b => b.Id == branchId);

        if (entity is null) return null;

        return new BranchModel
        {
            Id    = entity.Id,
            Name  = entity.Name ?? string.Empty,
            Owner = new CompanyModel
            {
                Id      = entity.Company.Id,
                Name    = entity.Company.Name    ?? string.Empty,
                INN     = entity.Company.Inn     ?? string.Empty,
                Address = entity.Company.Address ?? string.Empty
            }
        };
    }

    public IActionResult Index()
    {
        var model = new BranchSettingsModel
        {
            Branches = LoadBranches()
        };
        return View(model);
    }

    [HttpGet]
    public IActionResult GetBranchSettings(Guid branchId)
    {
        var branch = FindBranch(branchId);
        if (branch is null)
            return NotFound(new { error = $"Филиал {branchId} не найден" });

        var settings = _settingsRepository.Load(branch)
                       ?? new LoadingSettingsModel
                       {
                           Id            = Guid.Empty,
                           Branch        = branch,
                           StartPosition = 0,
                           BatchSize     = 1000
                       };

        return Json(new
        {
            branchId      = branch.Id,
            branchName    = branch.Name,
            settingsId    = settings.Id,
            startPosition = settings.StartPosition,
            batchSize     = settings.BatchSize
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveSettings(BranchSettingsModel model)
    {
        model.Branches = LoadBranches();

        if (!ModelState.IsValid)
            return View("Index", model);

        var branchId = model.Branch?.Id ?? Guid.Empty;
        var branch   = FindBranch(branchId);

        if (branch is null)
        {
            ModelState.AddModelError(string.Empty,
                $"Филиал с кодом {branchId} не найден в базе данных.");
            return View("Index", model);
        }

        var settings = new LoadingSettingsModel
        {
            Id            = model.Branch!.Settings?.Id ?? Guid.NewGuid(),
            Branch        = branch,
            StartPosition = model.Branch.Settings?.StartPosition  ?? 0,
            BatchSize     = model.Branch.Settings?.BatchSize      ?? 1000
        };

        // Доменная валидация (DomainModel.Validate)
        if (!settings.Validate())
        {
            ModelState.AddModelError(string.Empty, settings.ErrorText);
            return View("Index", model);
        }

        try
        {
            _settingsRepository.Save(settings);
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty,
                $"Ошибка при сохранении: {ex.Message}");
            return View("Index", model);
        }

        model.Branch = new BranchModel
        {
            Id       = branch.Id,
            Name     = branch.Name,
            Owner    = branch.Owner,
            Settings = settings
        };

        TempData["SuccessMessage"] =
            $"Настройки филиала «{branch.Name}» успешно сохранены.";

        return View("SaveSettings", model);
    }

    public IActionResult SallingReport()   => View();
    public IActionResult RevenueReport()   => View();
    public IActionResult WorkScheduleReport() => View();
}