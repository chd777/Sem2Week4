using Sem2Week4.Dto.Request;
using Sem2Week4.Dto.Response;
using Sem2Week4.Services.Implementations;

namespace Sem2Week4.Services.Interfaces
{
    public interface IAuthService
    {
        Task<RegistrationResponse> RegisterUserAsync(RegisterUserDto registerUserDto);
        Task<LoginResponse> LoginUserAsync(LoginUserDto loginUserDto);
    }
}