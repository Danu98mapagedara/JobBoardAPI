namespace JobBoardAPI.DTOs
{
    public class UserRegisterDTO
    {
      public required string Email { get; set; }
        public required string Password { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string UserType { get; set; } // "Employer" or "Candidate"
    }
}