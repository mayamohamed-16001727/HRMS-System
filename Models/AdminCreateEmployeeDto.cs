namespace WebApplication_4.Models
{
    public class AdminCreateEmployeeDto
    {
        public string? FirstName { get; set; }
        public string ?LastName { get; set; }
       
        public string? NationalID { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string? CountryOfBirth { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? EmergencyContactName { get; set; }
        public string? EmergencyContactPhone { get; set; }
        public string? Relationship { get; set; }
        public string? Biography { get; set; }
        public string? EmploymentProgress { get; set; }
        public string? AccountStatus { get; set; }
        public string? EmploymentStatus { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
        public int ProfileCompletion { get; set; }
        public int? DepartmentId { get; set; }
        public int? PositionId { get; set; }
        public int? ManagerId { get; set; }
        public int ContractId { get; set; }
        public int TaxFormId { get; set; }
        public int SalaryTypeId { get; set; }
        public int PayGradeId { get; set; }
        public int? RoleId { get; set; }
    }
}
