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
        public async Task< IActionResult> create(CreateMemberViewModel createMemberView,CancellationToken ct)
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
    }
}
