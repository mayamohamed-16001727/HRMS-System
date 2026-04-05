using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient; 
using Microsoft.EntityFrameworkCore;
using WebApplication_4.Models;

namespace WebApplication_4.Controllers
{
    
    public class MissionsController : Controller
    {
        private readonly HRMSContext _context;

        public MissionsController(HRMSContext context)
        {
            _context = context;
        }

        
        [Authorize(Roles = "Employee")]
        [HttpGet]
        public async Task<IActionResult> MyMissions(int employeeId)
        {
            var missions = await _context.MissionViewModel
                .FromSqlInterpolated($"EXEC ViewMyMissions @EmployeeID={employeeId}")
                .ToListAsync();

            return View(missions);
        }
     
        [Authorize(Roles = "HRAdmin")]
        [HttpGet]
        public IActionResult Assign()
        {
            PopulateEmployeeManagerViewData();
            return View(new MissionAssignmentDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assign(MissionAssignmentDto model)
        {
            if (!ModelState.IsValid)
            {
                PopulateEmployeeManagerViewData(model.EmployeeId, model.ManagerId);
                return View(model);
            }

            try
            {
                await using var connection = _context.Database.GetDbConnection();
                await connection.OpenAsync();

                await using var command = connection.CreateCommand();
                command.CommandText = "AssignMission";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@EmployeeID", model.EmployeeId));
                command.Parameters.Add(new SqlParameter("@ManagerID", model.ManagerId));
                command.Parameters.Add(new SqlParameter("@Destination", model.Destination));
                command.Parameters.Add(new SqlParameter("@StartDate", model.StartDate));
                command.Parameters.Add(new SqlParameter("@EndDate", model.EndDate));

                var result = await command.ExecuteScalarAsync(); 
                TempData["SuccessMessage"] = result?.ToString() ?? "Mission Assigned Successfully.";
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(int id, [FromQuery] string remarks)
        {
            int managerId = 1034; 

            try
            {
                await using var connection = _context.Database.GetDbConnection();
                await connection.OpenAsync();

                await using var command = connection.CreateCommand();
                command.CommandText = "ApproveMissionCompletion";
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add(new SqlParameter("@MissionID", id));
                command.Parameters.Add(new SqlParameter("@ManagerID", managerId));
                command.Parameters.Add(new SqlParameter("@Remarks", remarks ?? ""));

                var result = await command.ExecuteScalarAsync();
                TempData["SuccessMessage"] = result?.ToString() ?? "Mission approved successfully.";
            }
            catch (System.Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

      
        private void PopulateEmployeeManagerViewData(int? employeeId = null, int? managerId = null)
        {
            var employeesList = _context.Employees?
                .Where(e => e.FirstName != null && e.EmployeeId != 0)
                .ToList() ?? new List<Employee>();

            ViewData["EmployeeId"] = new SelectList(employeesList, "EmployeeId", "FirstName", employeeId);
            ViewData["ManagerId"] = new SelectList(employeesList, "EmployeeId", "FirstName", managerId);
        }

      public async Task<IActionResult> Index()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            if (role == "Employee")
            {
                var missions = await _context.Missions
                    .Where(m => m.EmployeeId == userId)
                    .ToListAsync();

                return View(missions);
            }

            return View(await _context.Missions.ToListAsync());
        }

        public async Task<IActionResult> PendingMissions()
        {
            var managerId = User.FindFirstValue(ClaimTypes.NameIdentifier); 

            var missions = await _context.Missions
                .Include(m => m.Employee)
                .Where(m => m.Status == "Pending" && m.Employee.ManagerId.ToString() == managerId)
                .ToListAsync();

            return View(missions);
        }

        
        public async Task<IActionResult> ManagerDashboard()
        {
            var managerIdClaim = User.FindFirst("EmployeeId")?.Value;
            if (managerIdClaim == null)
            {
                return Unauthorized();
            }

            int managerId = int.Parse(managerIdClaim);

         
            var missions = await _context.Missions
                .Include(m => m.Employee)
                .Where(m => m.ManagerId == managerId && m.Status == "Pending")
                .ToListAsync();

            if (missions == null)
                missions = new List<Mission>();

            return View(missions);
        }    }
    }