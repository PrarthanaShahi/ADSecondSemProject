using L3C4WebApi.Data.Entities;
using L3C4WebApi.Dtos.Request;
using L3C4WebApi.Services.Implementations;
using L3C4WebApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace L3C4WebApi.Controllers
{
	[Route("api/[controller]s")]
	[ApiController]
	public class ModuleController(IModuleService moduleSerivce) : ControllerBase
	{
		[HttpPost]
		public async Task<IActionResult> AddModule(ModuleCreateDto moduleDto)
		{
			var response = await moduleSerivce.AddModuleAsync(moduleDto);
			return Ok(response);
		}
	}
}
