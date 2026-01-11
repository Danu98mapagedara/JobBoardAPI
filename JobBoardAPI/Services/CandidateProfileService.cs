using JobBoardAPI.Data;
using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using JobBoardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobBoardAPI.Services
{
    public class CandidateProfileService : ICandidateProfileService
    {
        private readonly JobBoardContext _context;
        private readonly ILogger<CandidateProfileService> _logger;

        public CandidateProfileService(JobBoardContext context, ILogger<CandidateProfileService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CandidateProfileDTO?> GetByIdAsync(int id)
        {
            try
            {
                var profile = await _context.CandidateProfiles
                    .FirstOrDefaultAsync(p => p.Id == id);

                return profile == null ? null : MapToDTO(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting profile {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<CandidateProfileDTO?> GetByUserIdAsync(int userId)
        {
            try
            {
                var profile = await _context.CandidateProfiles
                    .FirstOrDefaultAsync(p => p.UserId == userId);

                return profile == null ? null : MapToDTO(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting profile for user {userId}: {ex.Message}");
                return null;
            }
        }

        public async Task<CandidateProfileDTO> CreateAsync(int userId, CreateCandidateProfileDTO dto)
        {
            try
            {
                // Check if user exists
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    throw new InvalidOperationException("User not found");

                // Check if profile already exists
                var existingProfile = await _context.CandidateProfiles
                    .FirstOrDefaultAsync(p => p.UserId == userId);
                
                if (existingProfile != null)
                    throw new InvalidOperationException("Profile already exists for this user");

                var profile = new CandidateProfile
                {
                    UserId = userId,
                    ResumeUrl = dto.ResumeUrl,
                    Skills = dto.Skills,
                    Experience = dto.Experience,
                    Education = dto.Education,
                    PhoneNumber = dto.PhoneNumber,
                    Bio = dto.Bio,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.CandidateProfiles.Add(profile);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Candidate profile created for user {userId}");

                return await GetByIdAsync(profile.Id) ?? new CandidateProfileDTO();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating profile: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, UpdateCandidateProfileDTO dto)
        {
            try
            {
                var profile = await _context.CandidateProfiles.FindAsync(id);
                if (profile == null)
                    return false;

                if (!string.IsNullOrEmpty(dto.ResumeUrl))
                    profile.ResumeUrl = dto.ResumeUrl;
                if (dto.Skills != null)
                    profile.Skills = dto.Skills;
                if (!string.IsNullOrEmpty(dto.Experience))
                    profile.Experience = dto.Experience;
                if (!string.IsNullOrEmpty(dto.Education))
                    profile.Education = dto.Education;
                if (!string.IsNullOrEmpty(dto.PhoneNumber))
                    profile.PhoneNumber = dto.PhoneNumber;
                if (!string.IsNullOrEmpty(dto.Bio))
                    profile.Bio = dto.Bio;

                profile.UpdatedAt = DateTime.UtcNow;

                _context.CandidateProfiles.Update(profile);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Profile updated: {id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating profile {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var profile = await _context.CandidateProfiles.FindAsync(id);
                if (profile == null)
                    return false;

                _context.CandidateProfiles.Remove(profile);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Profile deleted: {id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting profile {id}: {ex.Message}");
                return false;
            }
        }

        private CandidateProfileDTO MapToDTO(CandidateProfile profile)
        {
            return new CandidateProfileDTO
            {
                Id = profile.Id,
                UserId = profile.UserId,
                ResumeUrl = profile.ResumeUrl,
                Skills = profile.Skills,
                Experience = profile.Experience,
                Education = profile.Education,
                PhoneNumber = profile.PhoneNumber,
                Bio = profile.Bio,
                UpdatedAt = profile.UpdatedAt
            };
        }
    }
}
