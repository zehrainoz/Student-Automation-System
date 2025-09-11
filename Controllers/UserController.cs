using Microsoft.AspNetCore.Mvc;
using StudentAutomationSystem.Api.Dtos;
using StudentAutomationSystem.Api.Services;

namespace StudentAutomationSystem.Api.Controllers
{
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        //Receives data from /register endpoint
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (request.Role == "Admin")
            {
                await _userService.RegisterAdminAsync(request.UserName, request.Password, request.FullName, request.Email);
            }
            else if (request.Role == "Teacher")
            {
                await _userService.RegisterTeacherAsync(request.UserName, request.Password, request.FullName, request.Email, request.Branch);
            }
            else
            {
                await _userService.RegisterStudentAsync(request.UserName, request.Password, request.FullName, request.Email, request.StudentNumber);
            }

            return Ok("User registered successfully.");
        }

        //Checks login from /login endpoint
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var result = await _userService.LoginAsync(request.UserName, request.Password);

            if (result.StartsWith("Login failed") || result == "User not found.")
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

    }
}