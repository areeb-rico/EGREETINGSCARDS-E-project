using Microsoft.AspNetCore.Mvc;

namespace EGREETINGSCARDS.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Managecards()
        {
            return View();
        }
        public IActionResult Manageusers()
        {
            return View();
        }
        public IActionResult Viewfeedback()
        {
            return View();
        }
        public IActionResult Managesubscription()
        {
            return View();
        }
    }
}
