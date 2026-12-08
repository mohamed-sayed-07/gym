using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using Gym_Mangement_System.Contexts;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.PlanVms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Mangement_System.Controllers
{ 
    public class PlanController:Controller
    {
        private IPlanServices _planServices;

        public PlanController(IPlanServices planServices)
        {
            _planServices = planServices;  
        }

        public async Task<IActionResult> index(CancellationToken ct= default)
        {
           
            var PlanViewModels=await _planServices.GetAllPlansAsync(ct);
            return View(PlanViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var PlanResult = await _planServices.GetPlanToUpdateAsync(id, ct);
            if (PlanResult == null)
            {
                TempData["ErrorMessage"] = "This plan cannot be edited";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return View(PlanResult);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModels Updatedplan, CancellationToken ct = default)

        {
            //validate Data \
            if (!ModelState.IsValid)
            {
                return View(Updatedplan);
            }
            var updatePlanResult = await _planServices.UpdatePlanAsync(id, Updatedplan, ct);
            if (updatePlanResult)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed To Update");
                return View(Updatedplan);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken ct)
        {

            var result = await _planServices.ToggleStatus(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan status changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to change status";
            }
            return RedirectToAction(nameof(index));
        }


        }
    }

