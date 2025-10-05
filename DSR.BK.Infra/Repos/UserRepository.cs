using DSR.BK.App.Interfaces;
using DSR.BK.Domain.Entities;
using DSR.BK.Infra.Data;
using DSR.BK.Infra.AppRepos;

namespace DSR.BK.Infra.Repos
{
    public class UserRepository : AppRepository<User>, IUserRepository
    {
        private readonly AppDbContext _appDbContext;
        public UserRepository(AppDbContext appDbContext) : base(appDbContext)
        {
            _appDbContext = appDbContext;
        }
    }
}
