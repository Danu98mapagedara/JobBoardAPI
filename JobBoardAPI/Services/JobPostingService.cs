using JobBoardAPI.Data;
using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using JobBoardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobBoardAPI.Services
{
    public class JobPostingService : IJobPostingService
    {
        private readonly JobBoardContext _context;
        private readonly ILogger<JobPostingService> _logger;

        public JobPostingService(JobBoardContext context, ILogger<JobPostingService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<JobPostingDTO?> GetByIdAsync(int id)
        {
            try
            {
                var job = await _context.JobPostings
                    .Include(j => j.Company)
                    .FirstOrDefaultAsync(j => j.Id == id && j.IsActive);

                if (job == null)
                    return null;

                // Increment view count
                job.ViewCount++;
                await _context.SaveChangesAsync();

                return MapToDTO(job);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting job by id {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<List<JobPostingDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var jobs = await _context.JobPostings
                    .Where(j => j.IsActive)
                    .Include(j => j.Company)
                    .OrderByDescending(j => j.PostedDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return jobs.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting all jobs: {ex.Message}");
                return new List<JobPostingDTO>();
            }
        }

        public async Task<JobPostingDTO> CreateAsync(int companyId, CreateJobPostingDTO dto)
        {
            try
            {
                // Verify company exists
                var company = await _context.Companies.FindAsync(companyId);
                if (company == null)
                    throw new InvalidOperationException("Company not found");

                var job = new JobPosting
                {
                    CompanyId = companyId,
                    Title = dto.Title,
                    Description = dto.Description,
                    Requirements = dto.Requirements,
                    Location = dto.Location,
                    JobType = dto.JobType,
                    SalaryRange = dto.SalaryRange,
                    RequiredSkills = dto.RequiredSkills,
                    PostedDate = DateTime.UtcNow,
                    ClosingDate = dto.ClosingDate,
                    IsActive = true,
                    ViewCount = 0
                };

                _context.JobPostings.Add(job);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Job created: {job.Title} by company {companyId}");

                return MapToDTO(job);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating job: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, UpdateJobPostingDTO dto)
        {
            try
            {
                var job = await _context.JobPostings.FindAsync(id);
                if (job == null)
                    return false;

                if (!string.IsNullOrEmpty(dto.Title))
                    job.Title = dto.Title;
                if (!string.IsNullOrEmpty(dto.Description))
                    job.Description = dto.Description;
                if (!string.IsNullOrEmpty(dto.Requirements))
                    job.Requirements = dto.Requirements;
                if (!string.IsNullOrEmpty(dto.Location))
                    job.Location = dto.Location;
                if (!string.IsNullOrEmpty(dto.JobType))
                    job.JobType = dto.JobType;
                if (!string.IsNullOrEmpty(dto.SalaryRange))
                    job.SalaryRange = dto.SalaryRange;
                if (dto.RequiredSkills != null)
                    job.RequiredSkills = dto.RequiredSkills;
                if (dto.ClosingDate.HasValue)
                    job.ClosingDate = dto.ClosingDate;

                _context.JobPostings.Update(job);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Job updated: {id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating job {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var job = await _context.JobPostings.FindAsync(id);
                if (job == null)
                    return false;

                job.IsActive = false; // Soft delete
                _context.JobPostings.Update(job);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Job deleted (soft): {id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting job {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<List<JobPostingDTO>> SearchAsync(string? location, string? jobType, string[]? skills, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var query = _context.JobPostings
                    .Where(j => j.IsActive)
                    .Include(j => j.Company)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(location))
                    query = query.Where(j => j.Location.Contains(location));

                if (!string.IsNullOrEmpty(jobType))
                    query = query.Where(j => j.JobType == jobType);

                if (skills != null && skills.Length > 0)
                    query = query.Where(j => j.RequiredSkills != null && 
                        j.RequiredSkills.Any(s => skills.Contains(s)));

                var jobs = await query
                    .OrderByDescending(j => j.PostedDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return jobs.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error searching jobs: {ex.Message}");
                return new List<JobPostingDTO>();
            }
        }

        public async Task<List<JobPostingDTO>> GetTrendingAsync(int count = 10)
        {
            try
            {
                var jobs = await _context.JobPostings
                    .Where(j => j.IsActive)
                    .Include(j => j.Company)
                    .OrderByDescending(j => j.ViewCount)
                    .ThenByDescending(j => j.PostedDate)
                    .Take(count)
                    .ToListAsync();

                return jobs.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting trending jobs: {ex.Message}");
                return new List<JobPostingDTO>();
            }
        }

        private JobPostingDTO MapToDTO(JobPosting job)
        {
            return new JobPostingDTO
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                Location = job.Location,
                SalaryRange = job.SalaryRange,
                JobType = job.JobType,
                RequiredSkills = job.RequiredSkills,
                CompanyName = job.Company?.Name,
                PostedDate = job.PostedDate,
                ViewCount = job.ViewCount,
                IsActive = job.IsActive
            };
        }
    }
}