using BillBuddy.BLL.Interfaces;
using BillBuddy.Filters;
using Microsoft.AspNetCore.Mvc;

namespace BillBuddy.Controllers
{
    [CustomAuthorize]
    public class DashboardController : Controller
    {
        private readonly IBillService billService;

        public DashboardController(IBillService billService)
        {
            this.billService = billService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var data = billService.GetDashboardData(userId.Value);

            ViewBag.UserName = HttpContext.Session.GetString("UserName");

            return View(data);
        }
    }
}