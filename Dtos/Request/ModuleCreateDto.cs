using System.ComponentModel.DataAnnotations;

namespace L3C4WebApi.Dtos.Request
{
	public class ModuleCreateDto
	{
		[Required]
		public string Title { get; set; }

		[Range(10, 30)]
		public int Credits { get; set; }

		[Range(1, int.MaxValue)]
		public int CourseId { get; set; }

	}
}
