using System.ComponentModel.DataAnnotations;

namespace JobBoardAPI.Models
{
    public class User
    {
   public int Id { get; set; }
        public required string Email { get; set; }
        public required string PasswordHash { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string UserType { get; set; } // "Employer" or "Candidate"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public CandidateProfile? CandidateProfile { get; set; }
        public Company? Company { get; set; }
        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}