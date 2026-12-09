
using Gym_Mangement_System.ViewModels.MemberVms;
using Gym_Mangement_System.ViewModels.Trainer;

namespace Gym_Mangement_System.Services.Interfaces
{
    public interface ITrainerService
    {
        public  Task<IEnumerable<TrainerViewModel>>GetAllTrainers(CancellationToken ct);
        public Task<bool> AddTrainer(CreateTrainerViewModel createTrainerViewModel , CancellationToken ct);

    }
}
