namespace WebApplication_4.Models
{
    
        public class CreatePersonalAccountDto
        {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int DepartmentId { get; set; }
        public int RoleId { get; set; }
        public DateTime HireDate { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? NationalId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? CountryOfBirth { get; set; }
    }

    
}
