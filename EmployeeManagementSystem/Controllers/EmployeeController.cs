using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using X.PagedList;
using X.PagedList.Extensions;

namespace EmployeeManagementSystem.Controllers
{
    // 🔓 Globally ab teenon roles is controller ke routes me enter ho sakte hain
    [Authorize(Roles = "Admin,HR,Employee")]
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 🔓 List view aur AJAX filtration dono roles ke liye enabled rahega
        public IActionResult Index(string search, int? page)
        {
            var employees = _context.Employees
                .Include(e => e.Department)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                employees = employees.Where(e => e.Name.StartsWith(search));
            }

            int pageSize = 20;
            int pageNumber = page ?? 1;

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_EmployeeTable", employees.ToPagedList(pageNumber, pageSize));
            }

            return View(employees.ToPagedList(pageNumber, pageSize));
        }

        // 🔐 LOCK: Naya employee create karna sirf Admin hi kar sakta hai
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(_context.Departments.ToList(), "Id", "DepartmentName");
            return View();
        }

        // 🔐 LOCK: Form submit handle process sirf Admin ke paas rahega
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(Employee employee)
        {
            // 🔥 BACKEND AUTOMATION GENERATOR ENGINE START (Credentials Generator)
            if (employee != null && !string.IsNullOrWhiteSpace(employee.Name))
            {
                // 1. Unique Username generated automatically
                string cleanName = employee.Name.Replace(" ", "").ToLower();
                int randomSuffix = new Random().Next(100, 999);
                employee.Username = $"{cleanName}{randomSuffix}";

                // 2. High-Security Temporary Password generated automatically
                string randomString = Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
                employee.Password = $"Emp@2026#{randomString}";
            }
            // 🔥 BACKEND AUTOMATION GENERATOR ENGINE END

            // Validation logic bypass for system-generated variables
            ModelState.Remove("Username");
            ModelState.Remove("Password");

            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"Field: {item.Key} | Error: {error.ErrorMessage}");
                    }
                }

                ViewBag.Departments = new SelectList(_context.Departments.ToList(), "Id", "DepartmentName", employee?.DepartmentId);
                return View(employee);
            }

            if (employee != null)
            {
                _context.Employees.Add(employee);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // 🔐 LOCK: Edit window open karna sirf Admin kar sakta hai
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                return NotFound();
            }

            ViewBag.Departments = new SelectList(_context.Departments.ToList(), "Id", "DepartmentName", employee.DepartmentId);
            return View(employee);
        }

        // 🔐 LOCK: Edit database records modifications processing locked for Admin
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(Employee employee)
        {
            ModelState.Remove("Username");
            ModelState.Remove("Password");

            if (ModelState.IsValid)
            {
                try
                {
                    if (employee != null)
                    {
                        var existingEmployee = _context.Employees.AsNoTracking().FirstOrDefault(e => e.Id == employee.Id);

                        if (existingEmployee != null)
                        {
                            employee.Username = existingEmployee.Username;
                            employee.Password = existingEmployee.Password;
                        }

                        _context.Employees.Update(employee);
                        _context.SaveChanges();
                    }

                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Database update failed: {ex.Message}");
                }
            }

            ViewBag.Departments = new SelectList(_context.Departments.ToList(), "Id", "DepartmentName", employee?.DepartmentId);
            return View(employee);
        }

        // 🔐 LOCK: Delete execution pipelines locked for Admin
        [HttpPost]
        [ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteConfirmed(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // 🔐 LOCK: Aapka AJAX standard real-time delete validation script endpoint, strictly for Admin
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteEmployee(int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                return Json(new { success = false });
            }

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return Json(new { success = true });
        }

        // 🔥 STEP UPGRADE: Is specific action ko Admin, HR aur Employee teeno access kar sakte hain apne browser se
        [Authorize(Roles = "Admin,HR,Employee")]
        public IActionResult PersonalProfile()
        {
            var loggedInName = User.Identity?.Name;
            if (string.IsNullOrEmpty(loggedInName))
            {
                return RedirectToAction("Login", "Account");
            }

            var currentEmployee = _context.Employees
                .Include(e => e.Department)
                .FirstOrDefault(e => (e.Username != null && e.Username.ToLower() == loggedInName.ToLower()) ||
                                     (e.Name != null && e.Name.ToLower() == loggedInName.ToLower()));

            if (currentEmployee == null)
            {
                return NotFound("Employee profile record not found.");
            }

            return View("PersonalProfile", currentEmployee);
        }
    }
}
