using JobBoardAPI.Data;
using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using JobBoardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobBoardAPI.Services
{
    public class SavedJobService : ISavedJobService
    {
        private readonly JobBoardContext _context;
        private readonly ILogger<SavedJobService> _logger;

        public SavedJobService(JobBoardContext context, ILogger<SavedJobService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SavedJobDTO?> GetByIdAsync(int id)
        {
            try
            {
                var savedJob = await _context.SavedJobs
                    .Include(s => s.JobPosting)
                    .FirstOrDefaultAsync(s => s.Id == id);

                return savedJob == null ? null : MapToDTO(savedJob);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting saved job {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<List<SavedJobDTO>> GetByCandidateAsync(int candidateId)
        {
            try
            {
                var savedJobs = await _context.SavedJobs
                    .Where(s => s.CandidateId == candidateId)
                    .Include(s => s.JobPosting)
                    .ThenInclude(j => j.Company)
                    .OrderByDescending(s => s.SavedDate)
                    .ToListAsync();

                return savedJobs.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting saved jobs for candidate {candidateId}: {ex.Message}");
                return new List<SavedJobDTO>();
            }
        }

        public async Task<SavedJobDTO> SaveJobAsync(int candidateId, CreateSavedJobDTO dto)
        {
            try
            {
                // Check if job exists
                var job = await _context.JobPostings.FindAsync(dto.JobPostingId);
                if (job == null)
                    throw new InvalidOperationException("Job not found");

                // Check if already saved
                var existingSave = await _context.SavedJobs
                    .FirstOrDefaultAsync(s => s.CandidateId == candidateId && s.JobPostingId == dto.JobPostingId);
                
                if (existingSave != null)
                    throw new InvalidOperationException("Job already saved");

                var savedJob = new SavedJob
                {
                    CandidateId = candidateId,
                    JobPostingId = dto.JobPostingId,
                    SavedDate = DateTime.UtcNow
                };

                _context.SavedJobs.Add(savedJob);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Job saved: Candidate {candidateId} saved job {dto.JobPostingId}");

                return await GetByIdAsync(savedJob.Id) ?? new SavedJobDTO();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error saving job: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> RemoveSavedJobAsync(int candidateId, int jobPostingId)
        {
            try
            {
                var savedJob = await _context.SavedJobs
                    .FirstOrDefaultAsync(s => s.CandidateId == candidateId && s.JobPostingId == jobPostingId);

                if (savedJob == null)
                    return false;

                _context.SavedJobs.Remove(savedJob);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Saved job removed: Candidate {candidateId}, Job {jobPostingId}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error removing saved job: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> IsSavedAsync(int candidateId, int jobPostingId)
        {
            try
            {
                return await _context.SavedJobs
                    .AnyAsync(s => s.CandidateId == candidateId && s.JobPostingId == jobPostingId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error checking if job is saved: {ex.Message}");
                return false;
            }
        }

      private SavedJobDTO MapToDTO(SavedJob savedJob)
{
    return new SavedJobDTO
    {
        Id = savedJob.Id,
        CandidateId = savedJob.CandidateId,
        JobPostingId = savedJob.JobPostingId,
        SavedDate = savedJob.SavedDate,
        JobTitle = savedJob.JobPosting?.Title ?? "N/A", // Provide default if null
        CompanyName = savedJob.JobPosting?.Company?.Name ?? "N/A" // Provide default if null
    };
}
    }
}
