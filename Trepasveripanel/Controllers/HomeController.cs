using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

using Trepasveripanel.Data; 
using Trepasveripanel.Models; 

namespace Trepasveripanel.Controllers 
{
    public class HomeController : Controller
    {
        private readonly TrepasDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(TrepasDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Ana Sayfa - Tüm personeli gösterir (kartlar halinde)
        public async Task<IActionResult> Index()
        {
            // Tüm personeli ilgili Departman ve Konum bilgileriyle birlikte çek
            var personelList = await _context.People
                                             .Include(p => p.Department)
                                             .Include(p => p.Location)
                                             .ToListAsync();
            return View(personelList);
        }

        public async Task<IActionResult> Search(string searchTerm)
        {
            IQueryable<Personel> people = _context.People
                                                  .Include(p => p.Department)
                                                  .Include(p => p.Location);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                people = people.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    (p.Department != null && p.Department.DepartmentName.ToLower().Contains(searchTerm)) ||
                    (p.Location != null && p.Location.LocationName.ToLower().Contains(searchTerm)) ||
                    p.Extension.ToString().Contains(searchTerm) // Dahili no aramasý
                );
            }

            var searchResults = await people.ToListAsync();
            return PartialView("_SearchResults", searchResults);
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