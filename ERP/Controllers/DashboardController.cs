using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Index", "Login");

            return View();
        }
    }
}