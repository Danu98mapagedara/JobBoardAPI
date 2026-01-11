namespace JobBoardAPI.DTOs
{
    public class ApplicationDTO
    {
       public int Id { get; set; }
        public int JobPostingId { get; set; }
        public int CandidateId { get; set; }
        public string Status { get; set; } = "Received"; 
        public string? CoverLetter { get; set; }
        public DateTime ApplicationDate { get; set; }
        public DateTime? ReviewedDate { get; set; }
    }

    public class CreateApplicationDTO
    {
        public int JobPostingId { get; set; }
        public string? CoverLetter { get; set; }
    }

    public class UpdateApplicationStatusDTO
    {
        public required string Status { get; set; } 
    }
}