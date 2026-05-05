using Sem2Week4.Dto.Request;

namespace Sem2Week4.Services.Interfaces
{
    public interface IModuleService
    {
        public Task<string> AddModuleAsync(ModelCreateDto modelDto);
        //update 
        //delete
        //getall Modules 
        //get Module by id
        //get Modules by course id
    }
}
