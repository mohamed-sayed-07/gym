using Gym_Mangement_System.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Mangement_System.Controllers
{
    public class MemberShipController: Controller
    {
        private readonly IMemberShipService _MemberShipServices ;

        public MemberShipController(IMemberShipService memberShipServices )
        {
            _MemberShipServices = memberShipServices;
        }
        public async Task<IActionResult> IndexAsync(CancellationToken ct)
        {
            var memberShip = await _MemberShipServices.GetAllMemberShip(ct);
            return View(memberShip);
        }
    }
}
