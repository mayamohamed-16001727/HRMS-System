using Microsoft.AspNetCore.Mvc;

namespace WebApplication_4.Controllers
{
    public class HRController : Controller
    {
        public IActionResult HRDashboard()
        {
            return View();
        }
    }
}
