using Microsoft.AspNetCore.Mvc;
using Sem2Week4.Data.Entities;
using Sem2Week4.Dto.Request;
using Sem2Week4.Services.Interfaces;
namespace Sem2Week4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModelsController(IModuleService moduleService): ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> AddModel(ModelCreateDto moduleDto)
        {
            var response = await moduleService.AddModuleAsync(moduleDto);
            return Ok(response);

        }
    }
}
