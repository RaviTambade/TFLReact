using Microsoft.AspNetCore.Mvc;
using SecureWebApp.Services;
using SecureWebApp.Entities;
using SecureWebApp.Dto;
using System.Data.Common;
using System.ComponentModel;

namespace SecureWebApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private IUserService _userService;

        //Dependency Injection (Constructor DI)
        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("authenticate")]
        public IActionResult Authenticate(CredentialRequest credential)
        {
            var response = _userService.Authenticate(credential);

            if (response == null)
                return BadRequest(new { message = "Username or password is incorrect" });
            return Ok(response);
        }
        

        [HttpPost("register")]
        public IActionResult Register(UserRequest userData)
        {
            User newUser=new User
            {
                Id=12,
                FirstName=userData.FirstName,
                LastName=userData.LastName,
                Username=userData.Username,
                Password=userData.Password
            };

            var response = _userService.Register(newUser);

            if (response == null)
                return BadRequest(new { message = "Username or password is incorrect" });
            return Ok(response);
        }


        [HttpGet("users")]
        public IActionResult GetAll()
        {
            var users = _userService.GetAll();
            return Ok(users);
        }
    }
}