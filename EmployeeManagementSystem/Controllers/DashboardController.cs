using EmployeeManagementSystem.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
// 💡 1. YAHAN New LIBRARY ADD KI HAI (Taaki .Include() function kaam kare)
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize(Roles = "Admin,HR")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalEmployees = _context.Employees.Count();

            ViewBag.TotalSalary = _context.Employees.Any()
                ? _context.Employees.Sum(x => x.Salary)
                : 0;

            ViewBag.AverageSalary = _context.Employees.Any()
                ? _context.Employees.Average(x => x.Salary)
                : 0;

            ViewBag.HighestSalary = _context.Employees.Any()
                ? _context.Employees.Max(x => x.Salary)
                : 0;

            var recentEmployees = _context.Employees
                .OrderByDescending(x => x.Id)
                .Take(5)
                .ToList();

            ViewBag.RecentEmployees = recentEmployees;

            return View();
        }

        public IActionResult Reports()
        {
            ViewBag.TotalEmployees = _context.Employees.Count();

            ViewBag.TotalSalary = _context.Employees.Any()
                ? _context.Employees.Sum(x => x.Salary)
                : 0;

            ViewBag.AverageSalary = _context.Employees.Any()
                ? _context.Employees.Average(x => x.Salary)
                : 0;

            ViewBag.HighestSalary = _context.Employees.Any()
                ? _context.Employees.Max(x => x.Salary)
                : 0;

            // 💡 2. YAHAN BADLAAV KIYA HAI: .Include(x => x.Department) ko joda hai
            var employees = _context.Employees
                .Include(x => x.Department)
                .OrderByDescending(x => x.Salary)
                .ToList();

            ViewBag.Employees = employees;

            return View();
        }
    }
}
