using Dapper;
using HRMS.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace HRMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveController : ControllerBase
    {
        private readonly DbService _db;
        public LeaveController(DbService db) { _db = db; }

        [HttpGet("pending/{managerId}")]
        public async Task<IActionResult> GetPending(int managerId)
        {
            using var connection = _db.CreateConnection();
            // Calls SP: GetPendingLeaveRequests
            var requests = await connection.QueryAsync("GetPendingLeaveRequests",
                new { ManagerID = managerId },
                commandType: CommandType.StoredProcedure);
            return Ok(requests);
        }

        [HttpPost("submit")]
        public async Task<IActionResult> Submit([FromBody] dynamic req)
        {
            using var connection = _db.CreateConnection();
            
            int leaveId = 1; 

            await connection.ExecuteAsync("SubmitLeaveRequest",
                new
                {
                    EmployeeID = req.employee_id,
                    LeaveTypeID = leaveId,
                    StartDate = req.start_date,
                    EndDate = req.end_date,
                    Reason = req.justification
                },
                commandType: CommandType.StoredProcedure);

            return Ok(new { Message = "Leave Submitted" });
        }

        [HttpPost("approve")]
        public async Task<IActionResult> Approve([FromBody] dynamic body)
        {
            using var connection = _db.CreateConnection();
            // Calls SP: ApproveLeaveRequest
            await connection.ExecuteAsync("ApproveLeaveRequest",
                new { LeaveRequestID = body.request_id, ApproverID = body.manager_id, Status = "Approved" },
                commandType: CommandType.StoredProcedure);
            return Ok(new { Message = "Approved" });
        }
    }
}
