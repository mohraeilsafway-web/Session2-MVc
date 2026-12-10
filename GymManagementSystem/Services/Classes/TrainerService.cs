using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Trainer;

namespace GymManagementSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepo;
        private readonly IMapper _mapper;
        private readonly ISessionRepository _sessionsRepo;
     
        private const string PhotosFolder = "TrainersPictures";
        public TrainerService(ITrainerRepository trainerRepo, IMapper mapper, ISessionRepository sessionsRepo)
                              
        {
            _trainerRepo = trainerRepo;
            _mapper = mapper;
            _sessionsRepo = sessionsRepo;
           
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-25);
            if (!isOldEnough)
                return false;
            var isPhoneExists = await _trainerRepo.AnyAsync(M => M.Phone == model.Phone, ct);
            if (isPhoneExists)
                return false;
            var isEmailExists = await _trainerRepo.AnyAsync(M => M.Email == model.Email, ct);
            if (isEmailExists)
                return false;

            

            var trainer = _mapper.Map<Trainer>(model);
            
            var result = await _trainerRepo.AddAsync(trainer, ct);
            
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T => T.Id == id, true, ct);
            if (trainer is null)
                return false;


          var hasCurrentSessions = await _sessionsRepo.AnyAsync(s => s.TrainerId == id && s.EndDate >= DateTime.Now && s.EndDate <= DateTime.Now, ct);

            if (hasCurrentSessions)
                return false;
            return await _trainerRepo.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllAsync(CancellationToken ct = default)
        {
           var result= await _trainerRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(result);

        }


        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetTrainerDetailsAsync(id, ct);
            if(trainer is  null) 
                return null;
            return _mapper.Map<Trainer,TrainerDetailsViewModel>(trainer);
            
        }

        public async Task<EditTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(M => M.Id == id, false, ct);
            return trainer is null ? null : _mapper.Map<EditTrainerViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, EditTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.FirstOrDefaultAsync(T=> T.Id == id, true, ct);
            if (trainer is null)
                return false;

            var isPhoneExists = await _trainerRepo.AnyAsync(T => T.Phone == model.Phone && T.Id != id, ct);
            if (isPhoneExists)
                return false;

            var isEmailExists = await _trainerRepo.AnyAsync(T => T.Email == model.Email && T.Id != id, ct);
            if (isEmailExists)
                return false;

            _mapper.Map<EditTrainerViewModel, Trainer>(model, trainer);

            var result = await _trainerRepo.UpdateAsync(ct);

            return result > 0;
        }
    }
}
