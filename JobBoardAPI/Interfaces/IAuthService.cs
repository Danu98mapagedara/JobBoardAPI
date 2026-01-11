using JobBoardAPI.DTOs;

namespace JobBoardAPI.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(UserRegisterDTO dto);
        Task<string> LoginAsync(string email, string password);
        Task<bool> ValidateTokenAsync(string token);
    }
}