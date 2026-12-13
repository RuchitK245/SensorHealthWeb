using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SensorHealthWeb.Data;

namespace SensorHealthWeb.Controllers
{
    public class AccountController : Controller
    {
        // ---------------------------------------------------------
        // LOGIN (GET)
        // ---------------------------------------------------------
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ---------------------------------------------------------
        // LOGIN (POST)
        // ---------------------------------------------------------
        [HttpPost]
   
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Please enter email and password.";
                return View();
            }

            var user = Database.ValidateUser(email, password);

            if (user == null)
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            // Store session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("UserEmail", user.Email);

            // Redirect based on actual DB role
            switch (user.Role)
            {
                case "Admin":
                    return RedirectToAction("Dashboard", "Admin");

                case "Clinician":
                    return RedirectToAction("Dashboard", "Clinician");

                case "Patient":
                default:
                    return RedirectToAction("Dashboard", "Patient");
            }
        }




        // ---------------------------------------------------------
        // REGISTER (GET)
        // ---------------------------------------------------------
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // ---------------------------------------------------------
        // REGISTER (POST)
        // ---------------------------------------------------------
        [HttpPost]
        public IActionResult Register(string email, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Email and password required.";
                return View();
            }

            // Check if email already exists
            bool exists = Database.CheckUserExists(email);
            if (exists)
            {
                ViewBag.Error = "This email is already registered.";
                return View();
            }

            // Create user
            Database.CreateUser(email, password, role);

            // Auto-login after registration
            var user = Database.ValidateUser(email, password);

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("UserEmail", user.Email);

            // Redirect by real role
            if (user.Role == "Clinician")
                return RedirectToAction("Dashboard", "Clinician");

            if (user.Role == "Patient")
                return RedirectToAction("Dashboard", "Patient");

            if (user.Role == "Admin")
                return RedirectToAction("Dashboard", "Admin");

            return RedirectToAction("Login");
        }
    }
}
