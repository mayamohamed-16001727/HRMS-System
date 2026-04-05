using System.Data;
using HRMS.API.Services;
using Microsoft.AspNetCore.Mvc;
using WebApplication_4.Models;

using Dapper;
namespace HRMS.API.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly DbService _db;

        public ProfileController(DbService db)
        {
            _db = db;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            using var connection = _db.CreateConnection();
          
            var result = await connection.QuerySingleOrDefaultAsync("ViewEmployeeInfo",
                new { EmployeeID = id },
                commandType: CommandType.StoredProcedure);

            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] Employee emp)
        {
            using var connection = _db.CreateConnection();
          
            await connection.ExecuteAsync("UpdateEmployeeInfo",
                new { EmployeeID = id, Email = emp.Email, Phone = emp.Phone, Address = emp.Address },
                commandType: CommandType.StoredProcedure);

            return Ok(new { Message = "Profile Updated" });
        }

    }
}
