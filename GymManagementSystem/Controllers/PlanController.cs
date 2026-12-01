using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.classes;
using GymManagementSystem.repository.interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {

        private readonly IPlanServics _planService;
        public PlanController(IPlanServics planService)
        {
            _planService = planService;

        }

        //Get/BaseURL/Plan
        //Get/BaseURL/Plan/Index
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
           var plans= await _planService.GetAllPlansAsync(ct);

            return View(plans);
        }


        //Get/BaseURL/Plan/Edit/1
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
           
            var result= await _planService.GetPlanToUpdateAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "can not edit this plan";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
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
            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Faild to update this plan");
                return View(UpdatedPlan);
            }
            TempData["SuccessMessage"] = "Plan updated successfully";
            return RedirectToAction(nameof(Index));

        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id,CancellationToken ct) { 

            var result = await _planService.ToggleActivationAsync(id,ct);
            if (result)
                TempData["SuccessMessage"] = "Plan status changed";
            else
                TempData["ErrorMessage"] = "Faild to change plan";
            return RedirectToAction(nameof(Index));
        }

    }

    }
