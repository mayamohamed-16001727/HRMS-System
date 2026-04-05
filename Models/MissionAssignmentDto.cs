namespace WebApplication_4.Models
{
    public class MissionAssignmentDto
    {
        public int EmployeeId { get; set; }
        public int ManagerId { get; set; }
        public string Destination { get; set; } = string.Empty; // Non-nullable for required input
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
    }
}
