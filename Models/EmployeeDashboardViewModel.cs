namespace WebApplication_4.Models
{
    public class EmployeeDashboardViewModel
    {
        public Employee Employee { get; set; } = null!;
        public List<Mission> Missions { get; set; } = new List<Mission>();
    }
}
