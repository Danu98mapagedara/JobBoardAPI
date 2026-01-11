using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobBoardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SavedJobsController : ControllerBase
    {
        private readonly ISavedJobService _savedJobService;
        private readonly ILogger<SavedJobsController> _logger;

        public SavedJobsController(ISavedJobService savedJobService, ILogger<SavedJobsController> logger)
        {
            _savedJobService = savedJobService;
            _logger = logger;
        }

        /// <summary>
        /// Get all saved jobs for current candidate
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<SavedJobDTO>>> GetMySavedJobs()
        {
            var candidateIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(candidateIdClaim, out int candidateId))
                return Unauthorized(new { message = "Invalid token" });

            var savedJobs = await _savedJobService.GetByCandidateAsync(candidateId);
            return Ok(savedJobs);
        }

        /// <summary>
        /// Get a specific saved job
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<SavedJobDTO>> GetById(int id)
        {
            var savedJob = await _savedJobService.GetByIdAsync(id);
            if (savedJob == null)
                return NotFound(new { message = "Saved job not found" });

            return Ok(savedJob);
        }

        /// <summary>
        /// Save a job
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<SavedJobDTO>> SaveJob([FromBody] CreateSavedJobDTO dto)
        {
            try
            {
                var candidateIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(candidateIdClaim, out int candidateId))
                    return Unauthorized(new { message = "Invalid token" });

                var savedJob = await _savedJobService.SaveJobAsync(candidateId, dto);
                return CreatedAtAction(nameof(GetById), new { id = savedJob.Id }, savedJob);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Remove saved job
        /// </summary>
        [HttpDelete("{jobPostingId}")]
        public async Task<IActionResult> RemoveSavedJob(int jobPostingId)
        {
            var candidateIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(candidateIdClaim, out int candidateId))
                return Unauthorized(new { message = "Invalid token" });

            var result = await _savedJobService.RemoveSavedJobAsync(candidateId, jobPostingId);
            if (!result)
                return NotFound(new { message = "Saved job not found" });

            return Ok(new { message = "Saved job removed successfully" });
        }

        /// <summary>
        /// Check if job is saved
        /// </summary>
        [HttpGet("{jobPostingId}/is-saved")]
        public async Task<ActionResult<bool>> IsSaved(int jobPostingId)
        {
            var candidateIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(candidateIdClaim, out int candidateId))
                return Unauthorized(new { message = "Invalid token" });

            var isSaved = await _savedJobService.IsSavedAsync(candidateId, jobPostingId);
            return Ok(new { isSaved });
        }
    }
}