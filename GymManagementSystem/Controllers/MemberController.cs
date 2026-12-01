using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberservice;
        public MemberController( IMemberService memberService) { 
        
        _memberservice = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var result = await _memberservice.GetAllAsync(ct);
            return View(result);
        }
        // Get/BaseURL/Member/Details/1
        public async Task<IActionResult> Details(int id ,CancellationToken ct)
        {
            var result= await _memberservice.GetMemberDetailsAsync(id,ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model,CancellationToken ct)
        {
            if(!ModelState.IsValid)
               return View(model);

            var result= await _memberservice.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "A Member with this email or phone number exists Or Member is not Old Enough");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member create successfully";
            return RedirectToAction(nameof(Index));
        

    }
    }
}
