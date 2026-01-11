using JobBoardAPI.DTOs;

namespace JobBoardAPI.Interfaces
{
    public interface IApplicationService
    {
        Task<ApplicationDTO> ApplyForJobAsync(int candidateId, CreateApplicationDTO dto);
        Task<List<ApplicationDTO>> GetApplicationsByJobAsync(int jobPostingId);
        Task<List<ApplicationDTO>> GetApplicationsByCandidateAsync(int candidateId);
        Task<bool> UpdateApplicationStatusAsync(int applicationId, string newStatus);
        Task<bool> DeleteApplicationAsync(int applicationId);
    }
}