using JobBoardAPI.DTOs;

namespace JobBoardAPI.Interfaces
{
    public interface ISavedJobService
    {
        Task<SavedJobDTO?> GetByIdAsync(int id);
        Task<List<SavedJobDTO>> GetByCandidateAsync(int candidateId);
        Task<SavedJobDTO> SaveJobAsync(int candidateId, CreateSavedJobDTO dto);
        Task<bool> RemoveSavedJobAsync(int candidateId, int jobPostingId);
        Task<bool> IsSavedAsync(int candidateId, int jobPostingId);
    }
}