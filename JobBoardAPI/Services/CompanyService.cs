using JobBoardAPI.Data;
using JobBoardAPI.DTOs;
using JobBoardAPI.Interfaces;
using JobBoardAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace JobBoardAPI.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly JobBoardContext _context;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(JobBoardContext context, ILogger<CompanyService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<CompanyDTO?> GetByIdAsync(int id)
        {
            try
            {
                var company = await _context.Companies
                    .Include(c => c.JobPostings)
                    .FirstOrDefaultAsync(c => c.Id == id);

                return company == null ? null : MapToDTO(company);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting company {id}: {ex.Message}");
                return null;
            }
        }

        public async Task<CompanyDTO?> GetByEmployerIdAsync(int employerId)
        {
            try
            {
                var company = await _context.Companies
                    .Include(c => c.JobPostings)
                    .FirstOrDefaultAsync(c => c.EmployerId == employerId);

                return company == null ? null : MapToDTO(company);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting company for employer {employerId}: {ex.Message}");
                return null;
            }
        }

        public async Task<List<CompanyDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var companies = await _context.Companies
                    .Include(c => c.JobPostings)
                    .OrderByDescending(c => c.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return companies.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting all companies: {ex.Message}");
                return new List<CompanyDTO>();
            }
        }

        public async Task<CompanyDTO> CreateAsync(int employerId, CreateCompanyDTO dto)
        {
            try
            {
                // Check if employer already has a company
                var existingCompany = await _context.Companies
                    .FirstOrDefaultAsync(c => c.EmployerId == employerId);
                
                if (existingCompany != null)
                    throw new InvalidOperationException("Employer already has a company profile");

                var company = new Company
                {
                    EmployerId = employerId,
                    Name = dto.Name,
                    Description = dto.Description,
                    Website = dto.Website,
                    Location = dto.Location,
                    Logo = dto.Logo,
                    EmployeeCount = dto.EmployeeCount,
                    Industry = dto.Industry,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Company created: {company.Name} by employer {employerId}");

                return await GetByIdAsync(company.Id) ?? new CompanyDTO();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating company: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(int id, UpdateCompanyDTO dto)
        {
            try
            {
                var company = await _context.Companies.FindAsync(id);
                if (company == null)
                    return false;

                if (!string.IsNullOrEmpty(dto.Name))
                    company.Name = dto.Name;
                if (!string.IsNullOrEmpty(dto.Description))
                    company.Description = dto.Description;
                if (!string.IsNullOrEmpty(dto.Website))
                    company.Website = dto.Website;
                if (!string.IsNullOrEmpty(dto.Location))
                    company.Location = dto.Location;
                if (!string.IsNullOrEmpty(dto.Logo))
                    company.Logo = dto.Logo;
                if (dto.EmployeeCount > 0)
                    company.EmployeeCount = dto.EmployeeCount;
                if (!string.IsNullOrEmpty(dto.Industry))
                    company.Industry = dto.Industry;

                _context.Companies.Update(company);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Company updated: {id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating company {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var company = await _context.Companies.FindAsync(id);
                if (company == null)
                    return false;

                _context.Companies.Remove(company);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Company deleted: {id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting company {id}: {ex.Message}");
                return false;
            }
        }

        public async Task<List<CompanyDTO>> SearchAsync(string? name, string? industry, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var query = _context.Companies
                    .Include(c => c.JobPostings)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(name))
                    query = query.Where(c => c.Name.Contains(name));

                if (!string.IsNullOrEmpty(industry))
                    query = query.Where(c => c.Industry != null && c.Industry.Contains(industry));

                var companies = await query
                    .OrderByDescending(c => c.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return companies.Select(MapToDTO).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error searching companies: {ex.Message}");
                return new List<CompanyDTO>();
            }
        }

       private CompanyDTO MapToDTO(Company company)
{
    return new CompanyDTO
    {
        Id = company.Id,
        Name = company.Name ?? string.Empty, // Provide default if null
        Description = company.Description,
        Website = company.Website,
        Location = company.Location ?? string.Empty, // Provide default if null
        Logo = company.Logo,
        EmployeeCount = company.EmployeeCount,
        Industry = company.Industry,
        CreatedAt = company.CreatedAt
    };
}
    }
}