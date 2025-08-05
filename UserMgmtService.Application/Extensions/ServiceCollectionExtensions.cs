using UserMgmtService.Domain.Services.Implementations;
using UserMgmtService.Domain.Services.Interfaces;
using UserMgmtService.Repository.Repositories.Implementations;
using UserMgmtService.Repository.Repositories.Interfaces;

namespace UserMgmtService.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register generic repository and service
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped(typeof(IGenericService<>), typeof(GenericService<>));

        // Register custom repository and service
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();

        return services;
    }

}
