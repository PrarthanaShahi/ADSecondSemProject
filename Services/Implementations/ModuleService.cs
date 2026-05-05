using L3C4WebApi.Data;
using L3C4WebApi.Data.Entities;
using L3C4WebApi.Dtos.Request;
using L3C4WebApi.Services.Interfaces;

namespace L3C4WebApi.Services.Implementations
{
	public class ModuleService(AppDbContext dbContext) : IModuleService
	{
		public async Task<string> AddModuleAsync(ModuleCreateDto moduleDto)
		{
			Module module = new Module
			{
				Title = moduleDto.Title,
				Credits = moduleDto.Credits,
				CourseId = moduleDto.CourseId
			};

			//check if courseid exist

			dbContext.Modules.Add(module);
			await dbContext.SaveChangesAsync();
			return "Successfully Inserted";
		}
	}
}
