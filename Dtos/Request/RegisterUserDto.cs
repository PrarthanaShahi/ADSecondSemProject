using System.ComponentModel.DataAnnotations;

namespace L3C4WebApi.Dtos.Request
{
	public class RegisterUserDto
	{
		[Required, StringLength(50)]
		public string FirstName { get; set; }

		[Required, StringLength(50)]
		public string LastName { get; set; }

		[Required]
		public string Phone { get; set; }

		[Required,EmailAddress]
		public string Email { get; set; }

		[Required]
		public string Password { get; set; }

		[Range(16,162)]
		public int Age { get; set; }
	}
}
