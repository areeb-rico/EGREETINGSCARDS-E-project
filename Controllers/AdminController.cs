using EGREETINGSCARDS.Database;
using EGREETINGSCARDS.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EGREETINGSCARDS.Controllers
{
    

    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        public AdminController(AppDbContext db)
        {
            _db = db;
        }
        

        public IActionResult Dashboard()
        {
            var role = HttpContext.Session.GetString("Role");
            if  (string.IsNullOrEmpty("Role"))
            {
                return RedirectToAction("Login", "Home");
            }
            if (role != "Admin")
            {
                return RedirectToAction("Dashboard", "");
            }
            return View();
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Managecards()
        {
            return View();
        }
        
        
        [HttpGet]
        public IActionResult Manageusers()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role == null)
                return RedirectToAction("Login", "Home");
            if (role != "Admin")
                return RedirectToAction("Index", "Home");

         ;
            return View(_db.Users.ToList());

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
