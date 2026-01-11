using JobBoardAPI.Data;
using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using JobBoardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobBoardAPI.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly JobBoardContext _context;
        private readonly ILogger<ApplicationService> _logger;

        public ApplicationService(JobBoardContext context, ILogger<ApplicationService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ApplicationDTO?> GetByIdAsync(int id)
        {
            try
            {
                var application = await _context.Applications
                    .Include(a => a.Candidate)
                    .Include(a => a.JobPosting)
                    .FirstOrDefaultAsync(a => a.Id == id);

                return application == null ? null : MapToDTO(application);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting application {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<List<ApplicationDTO>> GetApplicationsByJobAsync(int jobPostingId)
        {
            try
            {
                var applications = await _context.Applications
                    .Where(a => a.JobPostingId == jobPostingId)
                    .Include(a => a.Candidate)
                    .OrderByDescending(a => a.ApplicationDate)
                    .ToListAsync();

                return applications.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting applications for job {jobPostingId}: {ex.Message}");
                return new List<ApplicationDTO>();
            }
        }

        public async Task<List<ApplicationDTO>> GetApplicationsByCandidateAsync(int candidateId)
        {
            try
            {
                var applications = await _context.Applications
                    .Where(a => a.CandidateId == candidateId)
                    .Include(a => a.JobPosting)
                    .ThenInclude(j => j.Company)
                    .OrderByDescending(a => a.ApplicationDate)
                    .ToListAsync();

                return applications.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting applications for candidate {candidateId}: {ex.Message}");
                return new List<ApplicationDTO>();
            }
        }

        public async Task<ApplicationDTO> ApplyForJobAsync(int candidateId, CreateApplicationDTO dto)
        {
            try
            {
                // Check if job exists
                var job = await _context.JobPostings.FindAsync(dto.JobPostingId);
                if (job == null)
                    throw new InvalidOperationException("Job not found");

                // Check if candidate already applied
                var existingApplication = await _context.Applications
                    .FirstOrDefaultAsync(a => a.CandidateId == candidateId && a.JobPostingId == dto.JobPostingId);
                
                if (existingApplication != null)
                    throw new InvalidOperationException("You have already applied for this job");

                // Create application
                var application = new Application
                {
                    JobPostingId = dto.JobPostingId,
                    CandidateId = candidateId,
                    CoverLetter = dto.CoverLetter,
                    Status = "Received",
                    ApplicationDate = DateTime.UtcNow
                };

                _context.Applications.Add(application);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Application created: Candidate {candidateId} applied for job {dto.JobPostingId}");

                return await GetByIdAsync(application.Id) ?? new ApplicationDTO();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error applying for job: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateStatusAsync(int applicationId, UpdateApplicationStatusDTO dto)
        {
            try
            {
                var application = await _context.Applications.FindAsync(applicationId);
                if (application == null)
                    return false;

                application.Status = dto.Status;
                application.ReviewedDate = DateTime.UtcNow;

                _context.Applications.Update(application);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Application status updated: {applicationId} -> {dto.Status}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating application {applicationId}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int applicationId)
        {
            try
            {
                var application = await _context.Applications.FindAsync(applicationId);
                if (application == null)
                    return false;

                _context.Applications.Remove(application);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Application deleted: {applicationId}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting application {applicationId}: {ex.Message}");
                return false;
            }
        }

        public async Task<int> GetApplicationCountByJobAsync(int jobPostingId)
        {
            try
            {
                return await _context.Applications
                    .CountAsync(a => a.JobPostingId == jobPostingId);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting application count: {ex.Message}");
                return 0;
            }
        }

       private ApplicationDTO MapToDTO(Application application)
{
    return new ApplicationDTO
    {
        Id = application.Id,
        JobPostingId = application.JobPostingId,
        CandidateId = application.CandidateId,
        Status = application.Status ?? "Received", 
        CoverLetter = application.CoverLetter,
        ApplicationDate = application.ApplicationDate,
        ReviewedDate = application.ReviewedDate
    };
}
    }
}