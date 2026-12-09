using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Mangement_System.Controllers
{
    public class TrainerController : Controller
    {
        private ITrainerService _TrainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _TrainerService = trainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Trainer = await _TrainerService.GetAllTrainers(ct);
            return View(Trainer);
        }
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            return View();
        }
        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid Data";
                return View(createTrainerViewModel);
            }

            var result = await _TrainerService.AddTrainer(createTrainerViewModel, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Created Successfully";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Trainer failed to create");

            return View(createTrainerViewModel);
        }
    }
}
