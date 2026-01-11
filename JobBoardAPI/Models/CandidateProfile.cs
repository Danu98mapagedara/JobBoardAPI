namespace JobBoardAPI.Models
{
    public class CandidateProfile
    {
      public int Id { get; set; }
        public int UserId { get; set; }
        public string? ResumeUrl { get; set; }
        public string[]? Skills { get; set; }
        public string? Experience { get; set; }
        public string? Education { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Bio { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User? User { get; set; }
    }
}