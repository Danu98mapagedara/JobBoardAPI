namespace JobBoardAPI.Models
{
    public class SavedJob
    {
      public int Id { get; set; }
        public int CandidateId { get; set; }
        public int JobPostingId { get; set; }
        public DateTime SavedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User? Candidate { get; set; }
        public JobPosting? JobPosting { get; set; }
    }
}