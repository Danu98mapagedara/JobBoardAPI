namespace JobBoardAPI.Models
{
    public class JobPosting
    {
         public int Id { get; set; }
        public int CompanyId { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public string? Requirements { get; set; }
        public required string Location { get; set; }
        public required string JobType { get; set; } // "Full-time", "Part-time", "Contract"
        public string? SalaryRange { get; set; }
        public string[]? RequiredSkills { get; set; }
        public DateTime PostedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ClosingDate { get; set; }
        public bool IsActive { get; set; } = true;
        public int ViewCount { get; set; }

        // Navigation properties
        public Company? Company { get; set; }
        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();
    }
}