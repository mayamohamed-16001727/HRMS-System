using HRMS.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Data;
namespace WebApplication_4.Controllers;
using Dapper;



[Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly DbService _db;
        public AttendanceController(DbService db) { _db = db; }

        [HttpPost("record")]
        public async Task<IActionResult> Record([FromBody] dynamic data)
        {
            using var connection = _db.CreateConnection();
           
            await connection.ExecuteAsync("RecordAttendance",
                new
                {
                    EmployeeID = data.employee_id,
                    ShiftID = 1, 
                    EntryTime = data.type == "IN" ? DateTime.Now.TimeOfDay : (TimeSpan?)null,
                    ExitTime = data.type == "OUT" ? DateTime.Now.TimeOfDay : (TimeSpan?)null
                },
                commandType: CommandType.StoredProcedure);

            return Ok("Attendance Recorded");
        }
   /* public IActionResult Record()
    {
        return View();
    }*/
}

