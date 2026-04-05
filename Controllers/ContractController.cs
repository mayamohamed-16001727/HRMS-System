
using HRMS.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using Dapper;
namespace HRMS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContractController : ControllerBase
    {
        private readonly DbService _db;
        public ContractController(DbService db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> GetActiveContracts()
        {
            using var connection = _db.CreateConnection();
            // Calls SP: GetActiveContracts
            var contracts = await connection.QueryAsync("GetActiveContracts", commandType: CommandType.StoredProcedure);
            return Ok(contracts);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContract([FromBody] dynamic contract)
        {
            using var connection = _db.CreateConnection();
            // Calls SP: CreateContract
            // Note: You need to map JSON body to SP parameters exactly
            await connection.ExecuteAsync("CreateContract",
                new
                {
                    EmployeeID = contract.employee_id,
                    Type = contract.type,
                    StartDate = contract.start_date,
                    EndDate = contract.end_date
                },
                commandType: CommandType.StoredProcedure);

            return Ok(new { Message = "Contract Created" });
        }
    }
}
