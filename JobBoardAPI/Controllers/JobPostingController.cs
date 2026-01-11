using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobPostingsController : ControllerBase
    {
        private readonly IJobPostingService _jobPostingService;
        private readonly ILogger<JobPostingsController> _logger;

        public JobPostingsController(IJobPostingService jobPostingService, ILogger<JobPostingsController> logger)
        {
            _jobPostingService = jobPostingService;
            _logger = logger;
        }

        /// <summary>
        /// Get all job postings with pagination
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<JobPostingDTO>>> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var jobs = await _jobPostingService.GetAllAsync(pageNumber, pageSize);
            return Ok(jobs);
        }

        /// <summary>
        /// Get a specific job posting by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<JobPostingDTO>> GetById(int id)
        {
            var job = await _jobPostingService.GetByIdAsync(id);
            if (job == null)
                return NotFound(new { message = "Job not found" });

            return Ok(job);
        }

        /// <summary>
        /// Search jobs with filters
        /// </summary>
        [HttpPost("search")]
        public async Task<ActionResult<List<JobPostingDTO>>> Search([FromBody] JobSearchDTO dto)
        {
            var jobs = await _jobPostingService.SearchAsync(
                dto.Location,
                dto.JobType,
                dto.Skills,
                dto.PageNumber,
                dto.PageSize
            );
            return Ok(jobs);
        }

        /// <summary>
        /// Get trending jobs
        /// </summary>
        [HttpGet("trending/jobs")]
        public async Task<ActionResult<List<JobPostingDTO>>> GetTrending([FromQuery] int count = 10)
        {
            var jobs = await _jobPostingService.GetTrendingAsync(count);
            return Ok(jobs);
        }

        /// <summary>
        /// Create a new job posting (Employer only)
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<JobPostingDTO>> Create([FromBody] CreateJobPostingDTO dto, [FromQuery] int companyId)
        {
            try
            {
                var job = await _jobPostingService.CreateAsync(companyId, dto);
                return CreatedAtAction(nameof(GetById), new { id = job.Id }, job);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update a job posting (Employer only)
        /// </summary>
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateJobPostingDTO dto)
        {
            var result = await _jobPostingService.UpdateAsync(id, dto);
            if (!result)
                return NotFound(new { message = "Job not found" });

            return Ok(new { message = "Job updated successfully" });
        }

        /// <summary>
        /// Delete a job posting (Employer only)
        /// </summary>
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _jobPostingService.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Job not found" });

            return Ok(new { message = "Job deleted successfully" });
        }
    }
}