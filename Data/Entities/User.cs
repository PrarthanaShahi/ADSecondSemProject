using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3C4WebApi.Data.Entities
{ 
	public class User : IdentityUser<Guid>
	{
		[Required, StringLength(50)]
		public string FirstName { get; set; }

		[Required, StringLength(50)]
		public string LastName { get; set; }

		[Required, Range(16,122)]
		public int Age { get; set; }
	}
}
