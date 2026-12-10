using GymManagementSystem.repository.interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.Plans;

namespace GymManagementSystem.Services.Classes
{
    public class PlanService : IPlanServics
    {
        private readonly IPlanRepository _planRepo;
        private readonly IMemberShipRepository _memberShipRepo;
        public PlanService(IPlanRepository planRepo,
                              IMemberShipRepository memberShipRepo)
        {
            _planRepo = planRepo;
            _memberShipRepo = memberShipRepo;

        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllAsync(ct : ct);
            var plansViewModel = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price,
            });
            return plansViewModel;
        }

        public async Task<UpdatedPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);


            if (plan is null || !plan.IsActive)
                return null;

            var hascurrentMemberShips = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hascurrentMemberShips)
                return null;

            var ViewModel = new UpdatedPlanViewModel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
            };
            return ViewModel;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetByIdAsync(id, ct);
            if (plan is null)
                return false;
            var hascurrentMemberShips = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if(hascurrentMemberShips && plan.IsActive) 
                return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatetAt = DateTime.Now;
            return await _planRepo.UpdateAsync(ct) > 0;

        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatedPlanViewModel UpdatedPlan, CancellationToken ct = default)
        {
           
            var plan = await _planRepo.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive)
           return false;

            var hascurrentMemberShips = await _memberShipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (hascurrentMemberShips)
            return false;

            plan.Description = UpdatedPlan.Description;
            plan.DurationDays = UpdatedPlan.DurationDays;
            plan.Price = UpdatedPlan.Price;
            plan.UpdatetAt = DateTime.Now;

            var result = await _planRepo.UpdateAsync(ct);
            return result > 0;
        }
    }
}
