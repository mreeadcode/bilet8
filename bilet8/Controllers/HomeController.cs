using System.Diagnostics;
using bilet8.DAL;
using bilet8.Models;
using bilet8.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace bilet8.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Project> projects = await _context.Projects.Include(p => p.Category).ToListAsync();
            HomeVM homeVM = new HomeVM
            {
                Projects = projects,
            };
            return View(homeVM);
        }

    }
}
