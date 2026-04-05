using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication_4.Models;

namespace WebApplication_4.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly HRMSContext _context;
        private readonly string _conn;

        public EmployeeController(HRMSContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var employeeIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            

            if (employeeIdClaim == null)
                return Unauthorized();

            int employeeId = int.Parse(employeeIdClaim);

            var employee = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.Position)
                .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);

            if (employee == null)
                return NotFound();

            var missions = await _context.Missions
                .Include(m => m.Manager)
                .Where(m => m.EmployeeId == employeeId)
                .OrderByDescending(m => m.StartDate)
                .ToListAsync();

            var model = new EmployeeDashboardViewModel
            {
                Employee = employee,
                Missions = missions
            };

            return View(model);
        }
        public IActionResult Profile()
        {
            int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            return View(_context.ViewEmployee(id));
        }

        [HttpPost]
        public IActionResult Update(string email, string phone, string address)
        {
            int id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            _context.UpdateEmployeeContact(id, email, phone, address);
            return RedirectToAction("Profile");
        }
        public Employee ViewEmployee(int employeeId)
        {
            using SqlConnection con = new(_conn);
            using SqlCommand cmd = new("ViewEmployeeInfo", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);

            con.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            return new Employee
            {
                EmployeeId = employeeId,
                FullName = r["FullName"].ToString(),
                Email = r["email"].ToString(),
                Phone = r["phone"].ToString(),
                Address = r["address"].ToString()
            };
        }

        public string UpdateEmployeeContact(int id, string email, string phone, string address)
        {
            using SqlConnection con = new(_conn);
            using SqlCommand cmd = new("UpdateEmployeeInfo", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeID", id);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Phone", phone);
            cmd.Parameters.AddWithValue("@Address", address);

            con.Open();
            return cmd.ExecuteScalar()?.ToString();
        }

        public string CreateContract(int employeeId, string type, DateTime start, DateTime end)
        {
            using SqlConnection con = new(_conn);
            using SqlCommand cmd = new("CreateContract", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@EmployeeID", employeeId);
            cmd.Parameters.AddWithValue("@Type", type);
            cmd.Parameters.AddWithValue("@StartDate", start);
            cmd.Parameters.AddWithValue("@EndDate", end);

            con.Open();
            return cmd.ExecuteScalar()?.ToString();
        }
    }

}

