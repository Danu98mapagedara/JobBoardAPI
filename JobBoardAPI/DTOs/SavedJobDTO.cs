namespace JobBoardAPI.DTOs
{
    public class SavedJobDTO
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }
        public int JobPostingId { get; set; }
        public DateTime SavedDate { get; set; }
        public string? JobTitle { get; set; }
        public string? CompanyName { get; set; }
    }

    public class CreateSavedJobDTO
    {
        public int JobPostingId { get; set; }
    }
}