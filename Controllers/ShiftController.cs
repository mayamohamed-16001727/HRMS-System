using HRMS.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication_4.Controllers
{
    [Authorize(Roles = "SystemAdmin,HRAdmin")]
    public class ShiftController : Controller
    {
        private readonly DbService _db;

        public ShiftController(DbService db)
        {
            _db = db;
        }

        
    }
}
