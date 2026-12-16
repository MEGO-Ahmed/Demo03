using Demo03.Models;
using Demo03.Repositories;
using Demo03.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demo03.Controllers;

public class PlanController : Controller
{
    private readonly IPlanRepository _planRepo;

    public PlanController(IPlanRepository planRepo)
    {
        _planRepo = planRepo;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var plans = await _planRepo.GetAllPlans()
            .OrderBy(plan => plan.Price)
            .ToListAsync(cancellationToken);

        return View(plans);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreatePlanViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePlanViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var plan = new Plan
        {
            Name = model.Name,
            Price = model.Price,
            DurationDays = model.DurationDays,
            Description = model.Description,
            IsActive = model.IsActive
        };

        await _planRepo.AddAsync(plan, cancellationToken);
        TempData["SuccessMessage"] = "Plan created successfully!";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id, CancellationToken cancellationToken)
    {
        if (!id.HasValue || id.Value <= 0)
        {
            return BadRequest();
        }

        var plan = await _planRepo.GetByIdAsync(id.Value, cancellationToken);
        if (plan is null)
        {
            return NotFound();
        }

        if (!plan.IsActive)
        {
            TempData["ErrorMessage"] = "Inactive plans can't be edited.";
            return RedirectToAction(nameof(Index));
        }

        var model = new UpdatePlanViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Price = plan.Price,
            DurationDays = plan.DurationDays,
            Description = plan.Description
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdatePlanViewModel model, CancellationToken cancellationToken)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var plan = await _planRepo.GetByIdAsync(model.Id, cancellationToken);
        if (plan is null)
        {
            return NotFound();
        }

        if (!plan.IsActive)
        {
            TempData["ErrorMessage"] = "Inactive plans can't be edited.";
            return RedirectToAction(nameof(Index));
        }

        plan.Price = model.Price;
        plan.DurationDays = model.DurationDays;
        plan.Description = model.Description;

        await _planRepo.UpdateAsync(plan, cancellationToken);
        TempData["SuccessMessage"] = "Plan updated successfully!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var plan = await _planRepo.GetByIdAsync(id, cancellationToken);
        if (plan is null)
        {
            return NotFound();
        }

        plan.IsActive = !plan.IsActive;
        await _planRepo.UpdateAsync(plan, cancellationToken);
        TempData["SuccessMessage"] = plan.IsActive
            ? "Plan activated successfully!"
            : "Plan deactivated successfully!";

        return RedirectToAction(nameof(Index));
    }
}
