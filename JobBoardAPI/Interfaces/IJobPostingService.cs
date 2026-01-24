using JobBoardAPI.DTOs;

namespace JobBoardAPI.Interfaces
{
    public interface IJobPostingService
    {
        Task<JobPostingDTO?> GetByIdAsync(int id);
        Task<List<JobPostingDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<JobPostingDTO> CreateAsync(int companyId, CreateJobPostingDTO dto);
        Task<bool> UpdateAsync(int id, UpdateJobPostingDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<List<JobPostingDTO>> SearchAsync(string? location, string? jobType, string[]? skills, int pageNumber = 1, int pageSize = 10);
        Task<List<JobPostingDTO>> GetTrendingAsync(int count = 10);
    }
}