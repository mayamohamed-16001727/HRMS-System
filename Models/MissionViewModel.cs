namespace WebApplication_4.Models
{
    public class MissionViewModel
    {
        public string? Destination { get; set; }
        public DateOnly Start_Date { get; set; }
        public DateOnly End_Date { get; set; }
        public string? Status { get; set; }
        public int Manager_Id { get; set; }
    }

}
