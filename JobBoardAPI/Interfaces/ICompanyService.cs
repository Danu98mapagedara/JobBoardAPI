using JobBoardAPI.DTOs;

namespace JobBoardAPI.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyDTO?> GetByIdAsync(int id);
        Task<CompanyDTO?> GetByEmployerIdAsync(int employerId);
        Task<List<CompanyDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<CompanyDTO> CreateAsync(int employerId, CreateCompanyDTO dto);
        Task<bool> UpdateAsync(int id, UpdateCompanyDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<List<CompanyDTO>> SearchAsync(string? name, string? industry, int pageNumber = 1, int pageSize = 10);
    }
}