using Microsoft.AspNetCore.Mvc;
using NetBanking.Services;

namespace NetBanking.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public readonly UserService _userService;   

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() { 
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }
    }
}
