using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobBoardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CandidateProfilesController : ControllerBase
    {
        private readonly ICandidateProfileService _profileService;
        private readonly ILogger<CandidateProfilesController> _logger;

        public CandidateProfilesController(ICandidateProfileService profileService, ILogger<CandidateProfilesController> logger)
        {
            _profileService = profileService;
            _logger = logger;
        }

        /// <summary>
        /// Get a specific candidate profile by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CandidateProfileDTO>> GetById(int id)
        {
            var profile = await _profileService.GetByIdAsync(id);
            if (profile == null)
                return NotFound(new { message = "Profile not found" });

            return Ok(profile);
        }

        /// <summary>
        /// Get my profile (logged-in candidate)
        /// </summary>
        [Authorize]
        [HttpGet("my-profile")]
        public async Task<ActionResult<CandidateProfileDTO>> GetMyProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized(new { message = "Invalid token" });

            var profile = await _profileService.GetByUserIdAsync(userId);
            if (profile == null)
                return NotFound(new { message = "Profile not found" });

            return Ok(profile);
        }

        /// <summary>
        /// Create a candidate profile
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<CandidateProfileDTO>> Create([FromBody] CreateCandidateProfileDTO dto)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userIdClaim, out int userId))
                    return Unauthorized(new { message = "Invalid token" });

                var profile = await _profileService.CreateAsync(userId, dto);
                return CreatedAtAction(nameof(GetById), new { id = profile.Id }, profile);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update candidate profile
        /// </summary>
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCandidateProfileDTO dto)
        {
            var result = await _profileService.UpdateAsync(id, dto);
            if (!result)
                return NotFound(new { message = "Profile not found" });

            return Ok(new { message = "Profile updated successfully" });
        }

        /// <summary>
        /// Delete candidate profile
        /// </summary>
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _profileService.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Profile not found" });

            return Ok(new { message = "Profile deleted successfully" });
        }
    }
}
