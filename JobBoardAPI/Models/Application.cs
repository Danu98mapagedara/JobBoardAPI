namespace JobBoardAPI.Models
{
    public class Application
    {
        public int Id { get; set; }
        public int JobPostingId { get; set; }
        public int CandidateId { get; set; }
        public string Status { get; set; } = "Received"; // Received, Reviewing, Accepted, Rejected
        public string? CoverLetter { get; set; }
        public DateTime ApplicationDate { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedDate { get; set; }

        // Navigation properties
        public JobPosting? JobPosting { get; set; }
        public User? Candidate { get; set; }
    }
}