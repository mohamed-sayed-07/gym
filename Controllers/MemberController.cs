using Gym_Mangement_System.Services.classes;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.MemberVms;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Mangement_System.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _MemberService;
        public MemberController(IMemberService memberService)
        {
            _MemberService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _MemberService.GetAllMembersAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var memberDetails = await _MemberService.GetMemberDetailsByIdAsync(id, ct);
            if (memberDetails == null)
            {
               TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            return View(memberDetails);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task< IActionResult> Create(CreateMemberViewModel createMemberView,CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                return View(createMemberView);
            }
          var result= await  _MemberService.CreateMemberAsync(createMemberView, ct);
            if(!result)
            {
                ModelState.AddModelError(string.Empty, "Invalid EMail or phone already exist");
                return View(createMemberView);

            }
            TempData["SuccessMEssage"] = "Member created successfully";
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var memberForEdit = await _MemberService.GetMemberForEditAsync(id, ct);
            if (memberForEdit == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(memberForEdit);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, EditMemberViewModel editMemberView, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(editMemberView);
            }

            var updated = await _MemberService.UpdateMemberAsync(id, editMemberView, ct);
            if (!updated)
            {
                ModelState.AddModelError(string.Empty, "Member not found, or email/phone already exists.");
                return View(editMemberView);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id , CancellationToken ct)
        {
            _MemberService.GetMemberDetailsByIdAsync( id, ct);
            return View();
        }
      

    }
}
