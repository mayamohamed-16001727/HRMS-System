namespace WebApplication_4.Models
{
    public class MissionResponseDto
    {
        public int MissionId { get; set; }
        public string? Destination { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        public string? Status { get; set; }
        public string? ManagerName { get; set; } // Added from the SQL output
    }
}
