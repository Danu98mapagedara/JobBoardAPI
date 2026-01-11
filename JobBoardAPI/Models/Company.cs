namespace JobBoardAPI.Models
{
    public class Company
    {
         public int Id { get; set; }
        public int EmployerId { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public string? Website { get; set; }
        public required string Location { get; set; }
        public string? Logo { get; set; }
        public int EmployeeCount { get; set; }
        public string? Industry { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User? Employer { get; set; }
        public ICollection<JobPosting> JobPostings { get; set; } = new List<JobPosting>();
    }
}