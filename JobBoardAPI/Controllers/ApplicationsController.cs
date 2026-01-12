using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobBoardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicationsController : ControllerBase
    {
        private readonly IApplicationService _applicationService;
        private readonly ILogger<ApplicationsController> _logger;

        public ApplicationsController(IApplicationService applicationService, ILogger<ApplicationsController> logger)
        {
            _applicationService = applicationService;
            _logger = logger;
        }

      
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ApplicationDTO>> GetById(int id)
        {
            var application = await _applicationService.GetByIdAsync(id);
            if (application == null)
                return NotFound(new { message = "Application not found" });

            return Ok(application);
        }

      
        [Authorize]
        [HttpGet("job/{jobPostingId}")]
        public async Task<ActionResult<List<ApplicationDTO>>> GetByJob(int jobPostingId)
        {
            var applications = await _applicationService.GetApplicationsByJobAsync(jobPostingId);
            return Ok(applications);
        }

      
        [Authorize]
        [HttpGet("candidate/{candidateId}")]
        public async Task<ActionResult<List<ApplicationDTO>>> GetByCandidate(int candidateId)
        {
            var applications = await _applicationService.GetApplicationsByCandidateAsync(candidateId);
            return Ok(applications);
        }

    
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ApplicationDTO>> Apply([FromBody] CreateApplicationDTO dto)
        {
            try
            {
                // Get candidate ID from JWT token
                var candidateIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(candidateIdClaim, out int candidateId))
                    return Unauthorized(new { message = "Invalid token" });

                var application = await _applicationService.ApplyForJobAsync(candidateId, dto);
                return CreatedAtAction(nameof(GetById), new { id = application.Id }, application);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    
        [Authorize]
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateApplicationStatusDTO dto)
        {
            var result = await _applicationService.UpdateStatusAsync(id, dto);
            if (!result)
                return NotFound(new { message = "Application not found" });

            return Ok(new { message = "Application status updated successfully" });
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _applicationService.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Application not found" });

            return Ok(new { message = "Application deleted successfully" });
        }

   
        [Authorize]
        [HttpGet("job/{jobPostingId}/count")]
        public async Task<ActionResult<int>> GetApplicationCount(int jobPostingId)
        {
            var count = await _applicationService.GetApplicationCountByJobAsync(jobPostingId);
            return Ok(new { jobPostingId, applicationCount = count });
        }
    }
}