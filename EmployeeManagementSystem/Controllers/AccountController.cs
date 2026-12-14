using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Threading.Tasks;

namespace EmployeeManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Login
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. Pehle check karein ki kya login credentials Master Users (Admin ya HR) table me hain
            var user = _context.Users.FirstOrDefault(x =>
                x.Username == model.Username &&
                x.Password == model.Password);

            string assignedRole = "";
            string finalDisplayName = "";

            if (user != null)
            {
                assignedRole = user.Role; // Database se "Admin" ya "HR" uthayega
                finalDisplayName = user.Username;
            }
            else
            {
                // 2. 🛡️ UPGRADE LAYER: Agar Admin/HR nahi mila, to Employees table me check karein!
                var employee = _context.Employees.FirstOrDefault(x =>
                    x.Username == model.Username &&
                    x.Password == model.Password);

                if (employee != null)
                {
                    assignedRole = "Employee";
                    // 💡 FIX DONE: Name ke bajay exact Username (emp7) pass kar rahe hain
                    finalDisplayName = employee.Username ?? "";
                }
            }

            // 3. Agar user dono me se kisi table me nahi mila to Error show karein
            if (string.IsNullOrEmpty(assignedRole))
            {
                ViewBag.Error = "Invalid Username or Password";
                return View(model);
            }

            // 💡 Null parameters check handles clear karne ke liye filter patterns lagaye hain
            var claims = new List<Claim>
            {
   
                new Claim(ClaimTypes.Name, finalDisplayName ?? "Unknown"),
               new Claim(ClaimTypes.Role, assignedRole ?? "Employee")
            
            };


            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // 5. 🔥 SMART ROUTING SYSTEM RULES
            if (assignedRole == "Employee")
            {
                // Agar normal employee login karega to dashboard nahi khulega, direct personal details panel par navigate hoga
                return RedirectToAction("PersonalProfile", "Employee");
            }

            return RedirectToAction("Index", "Employee");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // 🔓 Access Denied module framework warning rendering node handler
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
