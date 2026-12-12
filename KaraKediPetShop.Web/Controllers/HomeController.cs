using System.Diagnostics;
using KaraKediPetShop.Web.Data;
using KaraKediPetShop.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KaraKediPetShop.Web.Models.Entities;

namespace KaraKediPetShop.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.ClinicCount = await _context.Clinics.CountAsync();
            ViewBag.ServiceCount = await _context.Services.CountAsync();
            var vets = await _userManager.GetUsersInRoleAsync("Veteriner");
            ViewBag.VetCount = vets.Count;
            ViewBag.FeaturedServices = await _context.Services.Include(s => s.Clinic).Take(6).ToListAsync();
            return View();
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
