using JobBoardAPI.DTOs;

namespace JobBoardAPI.Interfaces
{
    public interface IApplicationService
    {
           Task<ApplicationDTO?> GetByIdAsync(int id);
        Task<List<ApplicationDTO>> GetApplicationsByJobAsync(int jobPostingId);
        Task<List<ApplicationDTO>> GetApplicationsByCandidateAsync(int candidateId);
        Task<ApplicationDTO> ApplyForJobAsync(int candidateId, CreateApplicationDTO dto);
        Task<bool> UpdateStatusAsync(int applicationId, UpdateApplicationStatusDTO dto);
        Task<bool> DeleteAsync(int applicationId);
        Task<int> GetApplicationCountByJobAsync(int jobPostingId);
    }
}