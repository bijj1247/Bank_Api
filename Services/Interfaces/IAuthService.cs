using Bank_API.DTOs.Response;
using Bank_API.DTOs.User;

namespace Bank_API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<UserResponseDTO> RegisterAdminAsync(RegisterUserDTO dto);
        Task<string> LoginAsync(LoginDTO dto);  // Returns JWT token
    }
}
