using Microsoft.AspNetCore.Mvc;
using MPFT_Clinic_Space.Data.Models;
using MPFT_Clinic_Space.Services.Interfaces;
namespace MPFT_Clinic_Space.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authService.ValidateLogin(request.Email, request.Password);
            if(result.IsSuccess)
                return Ok(result);
            else
                return Unauthorized(result);
        }
    }
}
