using JobBoardAPI.DTOs;

namespace JobBoardAPI.Interfaces
{
    public interface ICandidateProfileService
    {
        Task<CandidateProfileDTO?> GetByIdAsync(int id);
        Task<CandidateProfileDTO?> GetByUserIdAsync(int userId);
        Task<CandidateProfileDTO> CreateAsync(int userId, CreateCandidateProfileDTO dto);
        Task<bool> UpdateAsync(int id, UpdateCandidateProfileDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}