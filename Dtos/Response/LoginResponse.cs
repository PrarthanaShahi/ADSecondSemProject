namespace L3C4WebApi.Dtos.Response
{
	public class LoginResponse
	{
		public bool Success { get; set; }
		public string? Message { get; set; }
		public string? Token { get; set; }
	}
}
