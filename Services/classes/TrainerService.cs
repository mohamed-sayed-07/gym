using AutoMapper;
using Gym_Mangement_System.Entities;
using Gym_Mangement_System.Repositories;
using Gym_Mangement_System.Repositories.Repositories.contract;
using Gym_Mangement_System.Services.Interfaces;
using Gym_Mangement_System.ViewModels.MemberVms;
using Gym_Mangement_System.ViewModels.Trainer;
using System.Linq.Expressions;

namespace Gym_Mangement_System.Services.classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;
        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }
       public async Task<IEnumerable<TrainerViewModel>> GetAllTrainers(CancellationToken ct)
        {
            var Trainers= await _trainerRepository.GetAllAsync(ct);
            var TrainersViewModel = _mapper.Map<IEnumerable<TrainerViewModel>>(Trainers);
            return TrainersViewModel;
        }

        public async Task<bool> AddTrainer(CreateTrainerViewModel createTrainerViewModel, CancellationToken ct)
        {
            if (await _trainerRepository.Anyasync(m => m.Email == createTrainerViewModel.Email, ct))
                return false;

            if (await _trainerRepository.Anyasync(m => m.PhoneNumber == createTrainerViewModel.PhoneNumber, ct))
                return false;
            var Trainer = _mapper.Map<Trainer>(createTrainerViewModel);
            Trainer.HireDate = DateTime.Now;
            return await _trainerRepository.AddAsync(Trainer,ct) > 0;
        }

    }
}
