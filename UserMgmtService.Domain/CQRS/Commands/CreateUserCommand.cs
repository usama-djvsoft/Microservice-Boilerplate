using UserMgmtService.Repository.Repositories.Interfaces;

namespace UserMgmtService.Domain.CQRS.Commands;

public class CreateUserCommand
{
    // TODO: Bind return type and input types
    public static async Task AddAsync(IGenericRepository<object> _repository, object payload)
    {
        // TODO: Get Context

        // TODO: Validate request data

        // TODO: Validate relation data

        // TODO: Map user request to database schema

        // TODO: Create data into database

        // TODO: Get data from CQRS query
        
        // TODO: Map data database schema to response schema
    }
}
