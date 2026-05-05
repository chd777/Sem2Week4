using System.Threading.Tasks;
using Sem2Week4.Dto.Request;
using Sem2Week4.Dto.Response;

namespace Sem2Week4.Services.Interfaces
{
    public interface IAuthService
    {
        Task<RegistrationResponse> RegisterUserAsync(RegisterUserDto registerUserDto);
        Task<LoginResponse> LoginUserAsync(LoginUserDto loginUserDto);
    }
}