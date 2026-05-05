using L3C4WebApi.Data;
using L3C4WebApi.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace L3C4WebApi.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CoursesController(AppDbContext dbContext) : ControllerBase
	{
		//private AppDbContext dbContext;

		//public CoursesController(AppDbContext dbContext) {
		//	this.dbContext = dbContext;
		//}

		[HttpPost]
		public IActionResult AddCourse(Course course)
		{
			dbContext.Courses.Add(course);
			dbContext.SaveChanges();
			return Ok("Successfully Inserted");
		}

		[HttpGet]
		public async Task<IActionResult> GetAllCourses()
		{
			List<string> fruits = new List<string> { "apple", "banana", "orange" };
			Console.WriteLine(fruits[3]);

			var allCourses = await dbContext.Courses.ToListAsync();
			return Ok(allCourses);
		}

		[HttpGet("modules")]
		public async Task<IActionResult> GetAllCoursesWithModules()
		{
			var allCourses = await dbContext.Courses.Select(
				c => new {c.Id, c.Name, c.DurationYears, Modules = c.Modules.Select(m => new { m.Id,m.Title })}).ToListAsync();
			return Ok(allCourses);
		}

		[HttpGet("{id:int}/modules")]
		public async Task<IActionResult> GetCourseModules(int id)
		{
			var courseModules = await dbContext.Courses.Where(c => c.Id == id).Select(
				c => new {c.Name,ModuleCount = c.Modules.Count, c.Modules}).ToListAsync();
			return Ok(courseModules);
		}




	}
}
