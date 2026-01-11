namespace JobBoardAPI.DTOs
{
    public class JobSearchDTO
    {
        public string? Location { get; set; }
        public string? JobType { get; set; }
        public string[]? Skills { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public string? CompanyName { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}