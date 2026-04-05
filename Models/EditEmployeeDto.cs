using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication_4.Models
{
    public class EditEmployeeDto
    {
        public int EmployeeId { get; set; }

      
        [Required(ErrorMessage = "First Name is required")]
        [StringLength(50)]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(50)]
        public string LastName { get; set; } = null!;

       
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [StringLength(100)]
        public string? Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(30)]
        public string? Phone { get; set; }

      
        public int? DepartmentId { get; set; }
        public int? PositionId { get; set; }
        public int? ManagerId { get; set; }

        
        public int? RoleId { get; set; }

       
    }
}

