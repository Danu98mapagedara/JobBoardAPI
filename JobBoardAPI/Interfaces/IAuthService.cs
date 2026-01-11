using JobBoardAPI.DTOs;

namespace JobBoardAPI.Interfaces
{
    public interface IAuthService
    {
           Task<AuthResponseDTO> RegisterAsync(UserRegisterDTO dto);
        Task<AuthResponseDTO> LoginAsync(UserLoginDTO dto);
    }
}