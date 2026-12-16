using GymManagementSystem.Entities;
using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberShip;
using GymManagementSystem.ViewModels.Sessions;
using GymManagementSystem.ViewModels.Trainer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class SessionController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _sessionService.GetAllAsync(ct);
            return View(result);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        private async Task PopulateDropDownListsAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(ct), "Id", "Name");

        }
        [HttpGet]
        public async Task<IActionResult> Create(int? trainerId, CancellationToken ct)
        {
            await PopulateDropDownListsAsync(ct);

            return View(new CreateSessionViewModel()
            {
                TrainerId = trainerId ?? 0
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.CreateSessionAsync(model, ct);

                if (result)
                {
                    TempData["SuccessMessage"] = "Session Created Successfully";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Failed To Create Session");
            }

            await PopulateDropDownListsAsync(ct);
            return View(model);
        }
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";

                return RedirectToAction(nameof(Index));
            }
            await PopulateDropDownListsAsync(ct);
            return View(session);

        }

        [HttpPost]
        
       
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownListsAsync(ct);
                return View(model);
            }

            var result = await _sessionService.UpdateSessionAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "Unable to update session. Check that the session is upcoming, the trainer exists, and there is no schedule conflict.");
                await PopulateDropDownListsAsync(ct);
                return View(model);
            }

            TempData["SuccessMessage"] = "Session Updated successfully";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Session Deleted successfully";
            else
                TempData["ErrorMessage"] = "Can not Delete This Session";

            return RedirectToAction(nameof(Index));
        }


    }
}
