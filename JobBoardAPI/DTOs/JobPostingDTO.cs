namespace JobBoardAPI.DTOs
{
    public class JobPostingDTO
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public required string Location { get; set; }
        public string? SalaryRange { get; set; }
        public required string JobType { get; set; }
        public string[]? RequiredSkills { get; set; }
        public string? CompanyName { get; set; }
        public DateTime PostedDate { get; set; }
        public int ViewCount { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateJobPostingDTO
    {
        public required string Title { get; set; }
        public required string Description { get; set; }
        public string? Requirements { get; set; }
        public required string Location { get; set; }
        public required string JobType { get; set; }
        public string? SalaryRange { get; set; }
        public string[]? RequiredSkills { get; set; }
        public DateTime? ClosingDate { get; set; }
    }

    public class UpdateJobPostingDTO
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Requirements { get; set; }
        public string? Location { get; set; }
        public string? JobType { get; set; }
        public string? SalaryRange { get; set; }
        public string[]? RequiredSkills { get; set; }
        public DateTime? ClosingDate { get; set; }
    }
}