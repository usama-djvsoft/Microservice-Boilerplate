using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserMgmtService.Domain.Services.Interfaces;

namespace UserMgmtService.Application.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // TODO: Create method to get all users by service interface
        // TODO: Create method to get by id users by service interface
        // TODO: Create method to create user by service interface
        // TODO: Create method to update user by service interface
        // TODO: Create method to delete user by service interface
    }
}
