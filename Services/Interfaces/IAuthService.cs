using L3C4WebApi.Dtos.Request;
using L3C4WebApi.Dtos.Response;

namespace L3C4WebApi.Services.Interfaces
{
	public interface IAuthService
	{
		public Task<RegistrationResponse> RegisterUserAsync(RegisterUserDto registerUserDto);
		public Task<LoginResponse> Login(LoginDto loginDto);
	}
}
