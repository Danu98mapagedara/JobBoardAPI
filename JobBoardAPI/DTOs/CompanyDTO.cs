namespace JobBoardAPI.DTOs
{
    public class CompanyDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public string? Website { get; set; }
        public required string Location { get; set; }
        public string? Logo { get; set; }
        public int EmployeeCount { get; set; }
        public string? Industry { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCompanyDTO
    {
        public required string Name { get; set; }
        public string? Description { get; set; }
        public string? Website { get; set; }
        public required string Location { get; set; }
        public string? Logo { get; set; }
        public int EmployeeCount { get; set; }
        public string? Industry { get; set; }
    }

    public class UpdateCompanyDTO
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Website { get; set; }
        public string? Location { get; set; }
        public string? Logo { get; set; }
        public int EmployeeCount { get; set; }
        public string? Industry { get; set; }
    }
}