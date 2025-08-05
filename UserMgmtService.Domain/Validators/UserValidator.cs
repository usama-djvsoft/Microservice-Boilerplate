using UserMgmtService.Repository.DB;

namespace UserMgmtService.Domain.Validators;

public class UserValidator
{

    // TODO: Update input and out types
    public static void DataValidation(object payload)
    {
        // TODO: validate payload data
    }
    
    // TODO: Update input and out types
    public static async Task DataRelationValidation(AppDbContext appContext, object payload)
    {
        // TODO: Verify user already exist or not

        // TODO: Verify relation data values from database

        // TODO: Return database data sets for mapping to save data
    }
}
