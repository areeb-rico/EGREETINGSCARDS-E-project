using Microsoft.AspNetCore.Mvc;

namespace EGREETINGSCARDS.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
