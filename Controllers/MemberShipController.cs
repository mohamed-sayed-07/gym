using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.Membershipvms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Mangement_System.Controllers
{
    public class MemberShipController: Controller
    {
        private readonly IMemberShipService _MemberShipServices ;

        public MemberShipController(IMemberShipService memberShipServices )
        {
            _MemberShipServices = memberShipServices;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberShip = await _MemberShipServices.GetAllMemberShip(ct);
            return View(memberShip);
        }
        public async Task< IActionResult> Create(CancellationToken ct)
        {
            //list members
            ViewBag.Members = new SelectList( await _MemberShipServices.GetMemberForDropDownMenuAsnyc(ct),"Id","Name");
            ViewBag.Plans = new SelectList(await _MemberShipServices.GetPlansForDropDownMenuAsnyc(ct),"Id","Name");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel CreateMemberShipship,CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
            var result= await _MemberShipServices.CreateMemberShipAsync(CreateMemberShipship,ct);
                if(result)
                {
                    TempData["SuccessMessage"] = "Membership created successfully.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Failed to create membership.");
            }
            return View(CreateMemberShipship);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId,CancellationToken ct)
        {
            var result = await _MemberShipServices.CancelMemberShipAsync(memberId, ct);
            if (result)
                TempData["SuccessMessage"] = "MemberShip Cancelled";
            else
                TempData["ErrorMessage"] = "Can't Cancel this MemberShip";

            return RedirectToAction("Index");
        }
    }
}
