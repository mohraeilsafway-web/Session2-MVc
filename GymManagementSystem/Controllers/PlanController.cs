using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.classes;
using GymManagementSystem.repository.interfaces;
using GymManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanRepository _planRepo;
        private readonly IMemberShipRepository _memberShipRepo;
        public PlanController(IPlanRepository planRepo,
                              IMemberShipRepository memberShipRepo)
        {
            _planRepo = planRepo;
           _memberShipRepo = memberShipRepo;

        }

        //Get/BaseURL/Plan
        //Get/BaseURL/Plan/Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepo.GetAllAsync(ct);
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id= p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price,
            });

            return View(plansViewModel);
        }


        //Get/BaseURL/Plan/Edit/1
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {

            var plan = await _planRepo.GetByIdAsync(id, ct);


            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            var hascurrentMemberShips = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now,ct);
            if (hascurrentMemberShips) {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));

            }
            var ViewModel = new UpdatedPlanViewModel()
            {
                PlanName = plan.Name,
                Description= plan.Description,
                DurationDays= plan.DurationDays,
                Price= plan.Price,
            };
            return View(ViewModel);
        }

        // post/BaseURL/Plan/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatedPlanViewModel UpdatedPlan, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(UpdatedPlan);
            }

            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            var hascurrentMemberShips = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hascurrentMemberShips)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }

            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Price = UpdatedPlan.Price;
            plan.UpdatetAt = DateTime.Now;

            var result = await _planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed to update plan");
            return View(UpdatedPlan);
        }

    }

    }
