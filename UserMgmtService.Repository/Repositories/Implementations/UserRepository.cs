using UserMgmtService.Repository.DB;
using UserMgmtService.Repository.Entities;
using UserMgmtService.Repository.Repositories.Interfaces;

namespace UserMgmtService.Repository.Repositories.Implementations;

public class UserRepository: GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }
}
