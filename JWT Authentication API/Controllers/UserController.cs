using ApplicationLayer.DTOs.UserDTOs;
using ApplicationLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Authentication_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly JWTService _jWTService;
        public UserController(UserService userService, JWTService jWTService)
        {
            this._jWTService = jWTService;
            this._userService = userService;
        }
        [HttpPost("register")]
        public IActionResult Register(RegisterRequest data)
        {
            try
            {
                var user = _userService.Register(data);
                return Ok(new {Res =  data });
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest data)
        {
            try
            {
                var user = _userService.Login(data);
                var token = _jWTService.GenerateToken(data.Username,user);
                return Ok(new { token = token });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}