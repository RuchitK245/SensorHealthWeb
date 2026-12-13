using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SensorHealthWeb.Data;

namespace SensorHealthWeb.Controllers
{
    public class AdminController : Controller
    {
        // Role guard
        private bool IsAdmin()
        {
            string role = HttpContext.Session.GetString("UserRole") ?? "";
            return role == "Admin";
        }

        // ---------------------------------------------------------
        // ADMIN DASHBOARD
        // ---------------------------------------------------------
        public IActionResult Dashboard()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            ViewBag.Users = Database.GetAllUsers();
            ViewBag.Feedback = Database.GetAllPatientFeedback();

            return View();
        }

        // ---------------------------------------------------------
        // DELETE USER
        // ---------------------------------------------------------
        public IActionResult DeleteUser(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            Database.DeleteUser(id);
            return RedirectToAction("Dashboard");
        
        }
        // --------------------------------------------
        // CREATE USER (GET)
        // --------------------------------------------
        public IActionResult CreateUser()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            return View();
        }

        // --------------------------------------------
        // CREATE USER (POST)
        // --------------------------------------------
        [HttpPost]
        public IActionResult CreateUser(string email, string password, string role)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Email and password required.";
                return View();
            }

            // Check if email exists
            if (Database.CheckUserExists(email))
            {
                ViewBag.Error = "This email already exists.";
                return View();
            }

            Database.CreateUser(email, password, role);

            return RedirectToAction("Dashboard");
        }

    }
}
