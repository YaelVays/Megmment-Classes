using MegmmentClasses.Core.Entities;
using MegmmentClasses.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace MegmmentClasses.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            var token = await _authService.LoginAsync(loginModel);

            if (token == null)
                return Unauthorized(new { Message = "שם משתמש או סיסמה שגויים." });

            return Ok(new { Token = token });
        }
    }
}