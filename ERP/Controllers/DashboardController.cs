using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            var username = HttpContext.Session.GetString("Username");
            var userId = HttpContext.Session.GetInt32("UserId");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Index", "Login");
            }

            ViewBag.Username = username;
            ViewBag.UserId = userId;

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}