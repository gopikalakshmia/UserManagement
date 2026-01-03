using BL;
using DL.Model;
using Microsoft.AspNetCore.Mvc;

namespace UserManagement.Controllers
{
    public class UserMgmtController : Controller
    {
        BLUserMgmt _blUser = new BLUserMgmt();
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(UserDetail user)
        {
            bool verifyUser=_blUser.UserAuthenitication(user);

            // Placeholder for authentication logic
            if (verifyUser)
            {
                return RedirectToAction("Home");
            }
            else
            {
                ViewBag.Message = "Invalid User ID or Password";
                return View("Index");
            }
        }
        public IActionResult Home()
        {
            return View();
        }
    }
}
