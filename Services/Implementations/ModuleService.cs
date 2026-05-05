using Sem2Week4.Services.Interfaces;
using Sem2Week4.Dto.Request;
using Sem2Week4.Data;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Sem2Week4.Data.Entities;

namespace Sem2Week4.Services.Implementations
{
    public class ModuleService (AppDbContext dbContext): IModuleService
    {
        public async Task<string> AddModuleAsync(ModelCreateDto modelDto)
        {
            Module module = new Module
            {
                Title = modelDto.Title,
                Credits = modelDto.Credits,
                CourseId = modelDto.CourseId
            };

            dbContext.Modules.Add(module);
            await dbContext.SaveChangesAsync();
            return $"Module {module.Title} added successfully.";
        }        

        
    }
}
