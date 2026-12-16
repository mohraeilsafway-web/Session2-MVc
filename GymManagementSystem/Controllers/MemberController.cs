using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IMemberService _memberservice;
        private readonly IAttachmentService _attachmentService;

        public MemberController( IMemberService memberService, IAttachmentService attachmentService) { 
        
            _memberservice = memberService;
            _attachmentService = attachmentService;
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
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberservice.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "A Member with this email or phone number exists Or Member is not Old Enough");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member create successfully";
            return RedirectToAction(nameof(Index));
        

        }

        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var member = await _memberservice.GetMemberToUpdateAsync(id,ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";

                return RedirectToAction(nameof(Index));
            }
            return View(member);

        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberservice.UpdateMemberAsync(id,model, ct);
            if (!result)
            {
                ModelState.AddModelError("", "A Member with this email or phone number exists");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Updated successfully";
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Delete(int id,CancellationToken ct)
        {
            var member= await _memberservice.GetMemberDetailsAsync(id,ct);
            if( member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberservice.DeleteMemberAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Member Deleted successfully";
            else

                TempData["ErrorMessage"] = "Can not Delete This Member";
            return RedirectToAction(nameof(Index));


        }

        
        public async Task<IActionResult> Picture(int id, CancellationToken ct)
        {
            var photo = await _memberservice.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo))
                return NotFound();

            var file = _attachmentService.GetFile(photo, "MembersPictures");
            if (file is null)
                return NotFound();

            return File(file.Value.FileStream, file.Value.ContentType);
        }
    }
}
