using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberShip;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _memberShipService.GetAllMemberShipsAsync(ct);
            return View(result);
        }

        private async Task PopulateDropDownListsAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
        }
        public async Task<IActionResult> Create(int? memberId,CancellationToken ct)
        {
            await PopulateDropDownListsAsync(ct);
            return View(new CreateMemberShipViewModel()
            {
                MemberId = memberId ?? 0,
                StartDate = DateTime.Now
            });
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _memberShipService.CreateMemberShipAsync(model, ct);

                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Failed To Create Membership");
            }

            await PopulateDropDownListsAsync(ct);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int Id, CancellationToken ct)
        {
            var result = await _memberShipService.CancelMembershipAsync(Id, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership Cancelled Successfully";
            else
                TempData["ErrorMessage"] = "Can't Cancel This Membership";

            return RedirectToAction(nameof(Index));
        }

    }
}
