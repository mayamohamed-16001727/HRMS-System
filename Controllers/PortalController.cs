using Microsoft.AspNetCore.Mvc;

namespace WebApplication_4.Controllers
{
    public class PortalController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Attendance()
        {
            return View();
        }
        public IActionResult Contracts()
        {
            return View();
        }
        public IActionResult Profile()
        {
            return View();
        }
        public IActionResult LeaveRequests()
        {
            return View();
        }

        public IActionResult LeaveApproval()
        {
            return View();
        }
    }
}
