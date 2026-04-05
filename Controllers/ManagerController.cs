using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication_4.Models;

namespace WebApplication_4.Controllers
{
    public class ManagerController : Controller
    {
        private HRMSContext _context;

        public ManagerController(HRMSContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> ManagerDashboard()
        {
            var managerIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (managerIdClaim == null)
                return Unauthorized();

            int managerId = int.Parse(managerIdClaim);

            var missions = await _context.Missions
                .Include(m => m.Employee)
                .Where(m =>
                    m.ManagerId == managerId &&
                    m.Status == "In Progress"
                )
                .ToListAsync();

            return View(missions);
        }
        public async Task<IActionResult> Approve(int missionId, string remarks)
        {
            var managerId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC ApproveMissionCompletion @MissionID, @ManagerID, @Remarks",
                new SqlParameter("@MissionID", missionId),
                new SqlParameter("@ManagerID", managerId),
                new SqlParameter("@Remarks", remarks ?? "")
            );

            TempData["Success"] = "Mission approved successfully.";
            return RedirectToAction("ManagerDashboard");
        }
       
        [HttpPost]
        public async Task<IActionResult> Reject(int missionId, string reason)
        {
            var managerId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value
            );

            var mission = await _context.Missions
                .FirstOrDefaultAsync(m =>
                    m.MissionId == missionId &&
                    m.ManagerId == managerId
                );

            if (mission == null)
                return Forbid(); 

            mission.Status = "Rejected";
            await _context.SaveChangesAsync();

            TempData["Success"] = "Mission rejected successfully.";
            return RedirectToAction("ManagerDashboard");
        }


    }

}
