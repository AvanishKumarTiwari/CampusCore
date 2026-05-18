using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using CampusCore.Models;
using CampusCore.Filters;

namespace CampusCore.Controllers
{
    [DemoAuthorize]
    public class AdminController : Controller
    {

        private readonly AppDb _db;
        public AdminController(AppDb db)
        {
            _db = db;
        }

        // Very small demo auth helper (based on demo cookie set at login)
        private bool IsAuthenticated()
        {
            var cookies = Request?.Cookies;
            if (cookies == null) return false;
            var role = cookies["AuthRole"];
            return !string.IsNullOrEmpty(role);
        }
        [HttpGet]
        public IActionResult CreateUser()  
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateUser(User Data)
        {
            // db 
            if (ModelState.IsValid) //true
            {
                _db.Users.Add(Data);
                _db.SaveChanges();    
                return RedirectToAction("Users");
            }

            // if validation failed, return to the same view so user can correct
            return View(Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteUser(int id)
        {
            var user = _db.Users.Find(id);
            if (user != null)
            {
                _db.Users.Remove(user);
                _db.SaveChanges();
            }
            return RedirectToAction("Users");
        }

        public IActionResult GetAllUsers() {
           var res = _db.Users.ToList();
            return View(res);
        }

        [HttpGet]
        public IActionResult GetAllAdmins()
        {
            var res = _db.Admins.ToList();
            return View(res);
        }

        public IActionResult AdminLogin() {
            // if already authenticated redirect to dashboard
            if (IsAuthenticated()) return RedirectToAction("AdminDashboard");
            return View();
        }

        [HttpGet]
        public IActionResult AdminRegister()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminRegister(string fullname, string email, string phone, string password, string confirmPassword)
        {
            if (string.IsNullOrEmpty(fullname) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Please fill required fields.");
                return View();
            }

            if (password != confirmPassword)
            {
                ModelState.AddModelError(string.Empty, "Passwords do not match.");
                return View();
            }

            // TODO: persist admin record (demo only)

            return RedirectToAction("AdminLogin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminLogin(string role, string email, string password)
        {
            // Very simple placeholder authentication - replace with real auth.
            if (string.IsNullOrEmpty(role))
            {
                ModelState.AddModelError(string.Empty, "Please select a role.");
                return View();
            }

            // For demo: accept any non-empty email/password
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError(string.Empty, "Email and password are required.");
                return View();
            }

            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                // set a simple auth cookie for demo purposes
                Response.Cookies.Append("AuthRole", "Admin", new Microsoft.AspNetCore.Http.CookieOptions
                {
                    HttpOnly = true,
                    Secure = false,
                    Expires = DateTimeOffset.UtcNow.AddHours(8)
                });

                return RedirectToAction("AdminDashboard", "Admin");
            }
            else if (role.Equals("HOD", StringComparison.OrdinalIgnoreCase))
            {
                Response.Cookies.Append("AuthRole", "HOD", new Microsoft.AspNetCore.Http.CookieOptions
                {
                    HttpOnly = true,
                    Secure = false,
                    Expires = DateTimeOffset.UtcNow.AddHours(8)
                });

                return RedirectToAction("Studentdashboard", "Admin");
            }

            // default
            return RedirectToAction("AdminLogin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // remove demo auth cookie
            if (Request.Cookies.ContainsKey("AuthRole"))
            {
                Response.Cookies.Delete("AuthRole");
            }

            return RedirectToAction("AdminLogin");
        }

        public IActionResult AdminDashboard()
        {
            return View();
        }
        public IActionResult Studentdashboard()
        {
            return View();
        }

        public IActionResult Products() 
        {
            return View();
        }

        public IActionResult Users()
        {
            var res = _db.Users.ToList();
            return View(res);
        }

        [HttpGet]
        public IActionResult EditUser(int id)
        {
            var user = _db.Users.Find(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(User data)
        {
            if (!ModelState.IsValid) return View(data);
            _db.Users.Update(data);
            _db.SaveChanges();
            return RedirectToAction("Users");
        }

        [HttpGet]
        public IActionResult CreateAdmin()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAdmin(Admin data)
        {
            if (!ModelState.IsValid) return View(data);

            _db.Admins.Add(data);
            _db.SaveChanges();

            return RedirectToAction("GetAllAdmins");
        }

        [HttpGet]
        public IActionResult EditAdmin(int id)
        {
            var admin = _db.Admins.Find(id);
            if (admin == null) return NotFound();
            return View(admin);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditAdmin(Admin data)
        {
            if (!ModelState.IsValid) return View(data);
            _db.Admins.Update(data);
            _db.SaveChanges();
            return RedirectToAction("GetAllAdmins");
        }

        [HttpGet]
        public IActionResult DeleteAdmin(int id)
        {
            var admin = _db.Admins.Find(id);
            if (admin == null) return NotFound();
            return View(admin);
        }

        [HttpPost, ActionName("DeleteAdmin")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAdminConfirmed(int id)
        {
            var admin = _db.Admins.Find(id);
            if (admin != null)
            {
                _db.Admins.Remove(admin);
                _db.SaveChanges();
            }
            return RedirectToAction("GetAllAdmins");
        }
    }
}
