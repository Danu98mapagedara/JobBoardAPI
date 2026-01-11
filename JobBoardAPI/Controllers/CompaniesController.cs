using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobBoardAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly ILogger<CompaniesController> _logger;

        public CompaniesController(ICompanyService companyService, ILogger<CompaniesController> logger)
        {
            _companyService = companyService;
            _logger = logger;
        }

        /// <summary>
        /// Get a specific company by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<CompanyDTO>> GetById(int id)
        {
            var company = await _companyService.GetByIdAsync(id);
            if (company == null)
                return NotFound(new { message = "Company not found" });

            return Ok(company);
        }

        /// <summary>
        /// Get company profile for logged-in employer
        /// </summary>
        [Authorize]
        [HttpGet("employer/my-company")]
        public async Task<ActionResult<CompanyDTO>> GetMyCompany()
        {
            var employerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(employerIdClaim, out int employerId))
                return Unauthorized(new { message = "Invalid token" });

            var company = await _companyService.GetByEmployerIdAsync(employerId);
            if (company == null)
                return NotFound(new { message = "Company profile not found" });

            return Ok(company);
        }

        /// <summary>
        /// Get all companies with pagination
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<CompanyDTO>>> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var companies = await _companyService.GetAllAsync(pageNumber, pageSize);
            return Ok(companies);
        }

        /// <summary>
        /// Search companies by name or industry
        /// </summary>
        [HttpPost("search")]
        public async Task<ActionResult<List<CompanyDTO>>> Search([FromBody] JobSearchDTO dto)
        {
            var companies = await _companyService.SearchAsync(
                dto.CompanyName,
                dto.JobType, // Using JobType as industry filter
                dto.PageNumber,
                dto.PageSize
            );
            return Ok(companies);
        }

        /// <summary>
        /// Create a company profile (Employer only)
        /// </summary>
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<CompanyDTO>> Create([FromBody] CreateCompanyDTO dto)
        {
            try
            {
                var employerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(employerIdClaim, out int employerId))
                    return Unauthorized(new { message = "Invalid token" });

                var company = await _companyService.CreateAsync(employerId, dto);
                return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update company profile (Employer only)
        /// </summary>
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCompanyDTO dto)
        {
            var result = await _companyService.UpdateAsync(id, dto);
            if (!result)
                return NotFound(new { message = "Company not found" });

            return Ok(new { message = "Company updated successfully" });
        }

        /// <summary>
        /// Delete company profile (Employer only)
        /// </summary>
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _companyService.DeleteAsync(id);
            if (!result)
                return NotFound(new { message = "Company not found" });

            return Ok(new { message = "Company deleted successfully" });
        }
    }
}