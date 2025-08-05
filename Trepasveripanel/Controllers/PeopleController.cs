using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Trepasveripanel.Data;
using Trepasveripanel.Models;

namespace Trepasveripanel.Controllers 
{
    public class PeopleController : Controller
    {
        private readonly TrepasDbContext _context;

        public PeopleController(TrepasDbContext context)
        {
            _context = context;
        }

     
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personel = await _context.People
                .Include(p => p.Department)
                .Include(p => p.Location)
                .FirstOrDefaultAsync(m => m.PersonId == id);
            if (personel == null)
            {
                return NotFound();
            }

            return View(personel);
        }
    }
}