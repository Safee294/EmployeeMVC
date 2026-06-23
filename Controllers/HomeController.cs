using System.Diagnostics;
using EmployeeMVC.Data;
using EmployeeMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMVC.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly employeedbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(employeedbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees.ToListAsync();

            ViewBag.TotalEmployees = employees.Count;
            ViewBag.ActiveEmployees = employees.Count; // Assuming all are active for now
            ViewBag.Departments = employees.Select(e => e.Department).Distinct().Count();
            ViewBag.NewThisMonth = employees.Count(e => e.JoiningDate > DateTime.Now.AddDays(-30));

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
