using L3C4WebApi.Dtos.Request;
using L3C4WebApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace L3C4WebApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController(IAuthService authService) : ControllerBase
	{
		[HttpPost("register")]
		public async Task<IActionResult> RegisterUser(RegisterUserDto userDto)
		{
			var response = await authService.RegisterUserAsync(userDto);
			//return response.Success? Ok(response):BadRequest(response);
			if (response.Success)
			{
				return Ok(response);
			}
			return BadRequest(response);
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login(LoginDto loginDto)
		{
			var loginResponse = await authService.Login(loginDto);
			if (loginResponse.Success)
			{
				return Ok(loginResponse);
			}
			return Unauthorized(loginResponse);
		}

	}
}
