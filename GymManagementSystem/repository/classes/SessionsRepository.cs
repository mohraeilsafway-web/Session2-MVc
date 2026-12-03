using GymManagementSystem.contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.repository.interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystem.repository.classes
{
    public class SessionsRepository : GenaricRepository<Session>, ISessionsRepository
    {
        private readonly GymDbContext _dbcontext;
        public SessionsRepository(GymDbContext dbcontext) : base(dbcontext) 
        {
            _dbcontext = dbcontext;
        }
       
    }
}
