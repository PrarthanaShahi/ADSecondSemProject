using L3C4WebApi.Dtos.Request;

namespace L3C4WebApi.Services.Interfaces
{
	public interface IModuleService
	{
		public Task<string> AddModuleAsync(ModuleCreateDto moduleDto);
		//update
		//delete
		//getbyid
		//getAllModule
		//getmodulewithcourse
	}
}
