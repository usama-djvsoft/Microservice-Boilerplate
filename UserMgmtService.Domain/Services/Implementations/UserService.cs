using UserMgmtService.Domain.Services.Interfaces;
using UserMgmtService.Repository.Entities;
using UserMgmtService.Repository.Repositories.Interfaces;

namespace UserMgmtService.Domain.Services.Implementations;

public class UserService : IUserService
{
    protected readonly IGenericRepository<User> _repository;

    public UserService(IGenericRepository<User> repository)
    {
        _repository = repository;
    }

    // TODO: Implement all interfaces methods
        // TODO: each method will call CQRS method
}