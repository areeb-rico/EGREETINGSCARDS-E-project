namespace EGREETINGSCARDS.Models
{
    public class Admin
    {
        public int AdminId { get; set; }
        public required string AdminName { get; set; } 
        public required string AdminEmail { get; set; }
        public required int PhoneNumber { get; set; }
        public required string Password { get; set; }
        public required DateTime CreatedAt { get; set; }
    }
}
