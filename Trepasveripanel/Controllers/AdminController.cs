using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Trepasveripanel.Data;
using Microsoft.EntityFrameworkCore;
using Trepasveripanel.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System; 

namespace Trepasveripanel.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly TrepasDbContext _context;

        public AdminController(TrepasDbContext context)
        {
            _context = context;
        }
        // Yönetici Paneli Gösterge Sayfası
        public async Task<IActionResult> Dashboard()
        {
            // Veritabanından sayıları çek
            var viewModel = new AdminDashboardViewModel
            {
                TotalPeople = await _context.People.CountAsync(),
                TotalDepartments = await _context.Departments.CountAsync(),
                TotalLocations = await _context.Locations.CountAsync()
            };

            return View(viewModel); 
        }

        
        public async Task<IActionResult> Personel(string searchString) // searchString parametresi eklendi
        {
            // Tüm personelleri departman ve konum bilgileriyle birlikte çek
            var personelList = _context.People
                                       .Include(p => p.Department)
                                       .Include(p => p.Location)
                                       .AsQueryable(); // Sorgulanabilir hale getiriyoruz

            // Eğer bir arama metni varsa, personele göre filtrele
            if (!string.IsNullOrEmpty(searchString))
            {
                // Arama metnini View'da tutmak için ViewData kullanıyoruz
                ViewData["CurrentFilter"] = searchString;

                personelList = personelList.Where(p => p.Name.Contains(searchString) ||
                                                       p.Extension.Contains(searchString) ||
                                                       (p.Department != null && p.Department.DepartmentName.Contains(searchString)) ||
                                                       (p.Location != null && p.Location.LocationName.Contains(searchString)));
            }

          
            return View(await personelList.ToListAsync());
        }

        
        public async Task<IActionResult> CreatePersonel()
        {
            var model = new PersonelCreateEditViewModel
            {
                Departmanlar = await _context.Departments
                                             .Select(d => new SelectListItem
                                             {
                                                 Value = d.DepartmentId.ToString(),
                                                 Text = d.DepartmentName
                                             }).ToListAsync(),
                Konumlar = await _context.Locations
                                         .Select(l => new SelectListItem
                                         {
                                             Value = l.LocationId.ToString(),
                                             Text = l.LocationName
                                         }).ToListAsync()
            };

            return View(model);
        }

        public async Task<IActionResult> EditPersonel(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var personel = await _context.People.FindAsync(id);
            if (personel == null)
            {
                return NotFound();
            }

            var model = new PersonelCreateEditViewModel
            {
                PersonId = personel.PersonId,
                Name = personel.Name,
                Extension = personel.Extension,
                DepartmentId = personel.DepartmentId.GetValueOrDefault(),
                LocationId = personel.LocationId.GetValueOrDefault(),
                Departmanlar = await _context.Departments
                                             .Select(d => new SelectListItem
                                             {
                                                 Value = d.DepartmentId.ToString(),
                                                 Text = d.DepartmentName,
                                                 Selected = (d.DepartmentId == personel.DepartmentId)
                                             }).ToListAsync(),
                Konumlar = await _context.Locations
                                         .Select(l => new SelectListItem
                                         {
                                             Value = l.LocationId.ToString(),
                                             Text = l.LocationName,
                                             Selected = (l.LocationId == personel.LocationId)
                                         }).ToListAsync()
            };

            return View("CreatePersonel", model);
        }


     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePersonel(PersonelCreateEditViewModel model)
        {
            ModelState.Remove("Departmanlar"); 
            ModelState.Remove("Konumlar");

            if (ModelState.IsValid)
            {
                try
                {
                    var personel = new Personel
                    {
                        Name = model.Name,
                        Extension = model.Extension,
                        DepartmentId = model.DepartmentId,
                        LocationId = model.LocationId
                    };

                    _context.People.Add(personel);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Personel başarıyla eklendi!";
                    return RedirectToAction(nameof(Personel));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"HATA: Personel eklenirken bir hata oluştu: {ex.Message}");
                    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                    ModelState.AddModelError(string.Empty, "Personel eklenirken bir hata oluştu. Lütfen tekrar deneyin.");
                }
            }

          
            model.Departmanlar = await _context.Departments
                                             .Select(d => new SelectListItem
                                             {
                                                 Value = d.DepartmentId.ToString(),
                                                 Text = d.DepartmentName
                                             }).ToListAsync();
            model.Konumlar = await _context.Locations
                                         .Select(l => new SelectListItem
                                         {
                                             Value = l.LocationId.ToString(),
                                             Text = l.LocationName
                                         }).ToListAsync();

            return View(model);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPersonel(int id, PersonelCreateEditViewModel model)
        {
            if (id != model.PersonId)
            {
                return NotFound();
            }

            ModelState.Remove("Departmanlar"); 
            ModelState.Remove("Konumlar");

            if (ModelState.IsValid)
            {
                try
                {
                    var personelToUpdate = await _context.People.FindAsync(id);

                    if (personelToUpdate == null)
                    {
                        return NotFound();
                    }

                    personelToUpdate.Name = model.Name;
                    personelToUpdate.Extension = model.Extension;
                    personelToUpdate.DepartmentId = model.DepartmentId;
                    personelToUpdate.LocationId = model.LocationId;

                    _context.Update(personelToUpdate);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Personel başarıyla güncellendi!";
                    return RedirectToAction(nameof(Personel));
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Personel güncellenirken aynı anda başka biri tarafından silinmişse veya değiştirilmişse
                    if (!PersonelExists(model.PersonId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw; // Diğer beklenmedik veritabanı hatalarını fırlat
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"HATA: Personel güncellenirken bir hata oluştu: {ex.Message}");
                    Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                    ModelState.AddModelError(string.Empty, "Personel güncellenirken bir hata oluştu. Lütfen tekrar deneyin.");
                }
            }

            
            model.Departmanlar = await _context.Departments
                                             .Select(d => new SelectListItem
                                             {
                                                 Value = d.DepartmentId.ToString(),
                                                 Text = d.DepartmentName,
                                                 Selected = (d.DepartmentId == model.DepartmentId)
                                             }).ToListAsync();
            model.Konumlar = await _context.Locations
                                         .Select(l => new SelectListItem
                                         {
                                             Value = l.LocationId.ToString(),
                                             Text = l.LocationName,
                                             Selected = (l.LocationId == model.LocationId)
                                         }).ToListAsync();

            return View("CreatePersonel", model);
        }

        
        public async Task<IActionResult> DetailsPersonel(int? id)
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


        
        public async Task<IActionResult> DeletePersonel(int? id)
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

        
        [HttpPost, ActionName("DeletePersonel")] 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePersonelConfirmed(int id)
        {
            var personel = await _context.People.FindAsync(id);

            if (personel == null)
            {
                TempData["ErrorMessage"] = "Silmeye çalıştığınız personel bulunamadı veya zaten silinmişti.";
                return RedirectToAction(nameof(Personel));
            }

            try
            {
                _context.People.Remove(personel);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Personel başarıyla silindi!";
                return RedirectToAction(nameof(Personel));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HATA: Personel silinirken bir hata oluştu: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                ModelState.AddModelError(string.Empty, "Personel silinirken bir hata oluştu. Lütfen tekrar deneyin.");

                // Hata durumunda, silme onay sayfasını tekrar göstermek için personeli tekrar yükle
                // Bu, kullanıcının neyi silmeye çalıştığını tekrar görmesini sağlar
                personel = await _context.People
                    .Include(p => p.Department)
                    .Include(p => p.Location)
                    .FirstOrDefaultAsync(m => m.PersonId == id);

                return View("DeletePersonel", personel);
            }
        }

        // Personelin veritabanında var olup olmadığını kontrol eden yardımcı metot
        private bool PersonelExists(int id)
        {
            return _context.People.Any(e => e.PersonId == id);
        }


       
        public async Task<IActionResult> Departments(string searchString)
        {
            var departments = from d in _context.Departments
                              select d;

            if (!string.IsNullOrEmpty(searchString))
            {
                ViewData["CurrentFilter"] = searchString;
                departments = departments.Where(d => d.DepartmentName.Contains(searchString));
            }

            return View(await departments.ToListAsync());
        }

        
        public async Task<IActionResult> DetailsDepartment(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .FirstOrDefaultAsync(m => m.DepartmentId == id);
            if (department == null)
            {
                return NotFound();
            }

            return View(department);
        }

        
        [HttpGet]
        public IActionResult CreateDepartment()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDepartment([Bind("DepartmentId,DepartmentName")] Department department)
        {
            // BURAYA EKLENDİ!
            ModelState.Remove("Personeller");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(department);
                    Console.WriteLine($"DEBUG: Departman objesi eklendi (henüz kaydedilmedi): Name={department.DepartmentName}");
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"DEBUG: Departman başarıyla kaydedildi: Name={department.DepartmentName}");

                    TempData["SuccessMessage"] = "Departman başarıyla eklendi.";
                    return RedirectToAction(nameof(Departments));
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
                {
                    Console.WriteLine($"HATA (DbUpdateException): Departman eklenirken bir veritabanı hatası oluştu. Mesaj: {dbEx.Message}");
                    if (dbEx.InnerException != null)
                    {
                        Console.WriteLine($"İç Hata Mesajı: {dbEx.InnerException.Message}");
                       
                    }
                    ModelState.AddModelError(string.Empty, "Departman eklenirken bir veritabanı hatası oluştu. Lütfen benzersiz bir isim kullandığınızdan emin olun.");
                    TempData["ErrorMessage"] = "Departman eklenirken bir hata oluştu: Veritabanı problemi.";
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"HATA (Genel Exception): Departman eklenirken beklenmeyen bir hata oluştu. Mesaj: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"Genel İç Hata Mesajı: {ex.InnerException.Message}");
                    }
                    ModelState.AddModelError(string.Empty, "Departman eklenirken beklenmeyen bir hata oluştu.");
                    TempData["ErrorMessage"] = "Departman eklenirken beklenmeyen bir hata oluştu.";
                }
            }
            
            return View(department);
        }
        
        public async Task<IActionResult> EditDepartment(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            return View(department);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditDepartment(int id, [Bind("DepartmentId,DepartmentName")] Department department)
        {
            if (id != department.DepartmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(department);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Departman başarıyla güncellendi!";
                    return RedirectToAction(nameof(Departments));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DepartmentExists(department.DepartmentId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Departman güncellenirken bir hata oluştu: {ex.Message}");
                    TempData["ErrorMessage"] = "Departman güncellenirken bir hata oluştu. Lütfen tekrar deneyin.";
                }
            }
            return View(department);
        }

        
        public async Task<IActionResult> DeleteDepartment(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var department = await _context.Departments
                .FirstOrDefaultAsync(m => m.DepartmentId == id);
            if (department == null)
            {
                return NotFound();
            }

       
            var hasRelatedPeople = await _context.People.AnyAsync(p => p.DepartmentId == id);
            if (hasRelatedPeople)
            {
                TempData["ErrorMessage"] = "Bu departmana bağlı personel olduğu için silinemez. Lütfen önce ilgili personelleri başka bir departmana taşıyın veya silin.";
                return RedirectToAction(nameof(Departments));
            }

            return View(department);
        }

        
        [HttpPost, ActionName("DeleteDepartment")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteDepartmentConfirmed(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                TempData["ErrorMessage"] = "Silmeye çalıştığınız departman bulunamadı veya zaten silinmişti.";
                return RedirectToAction(nameof(Departments));
            }

            // Departmana bağlı personel var mı tekrar kontrol et (POST request'te de güvenlik için)
            var hasRelatedPeople = await _context.People.AnyAsync(p => p.DepartmentId == id);
            if (hasRelatedPeople)
            {
                TempData["ErrorMessage"] = "Bu departmana bağlı personel olduğu için silinemez. Lütfen önce ilgili personelleri başka bir departmana taşıyın veya silin.";
                return RedirectToAction(nameof(Departments)); // Veya DeleteDepartment view'ına geri dönebilirsiniz
            }

            try
            {
                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Departman başarıyla silindi!";
                return RedirectToAction(nameof(Departments));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HATA: Departman silinirken bir hata oluştu: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = "Departman silinirken bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction(nameof(DeleteDepartment), new { id = id }); // Silme onay sayfasına hata ile geri dön
            }
        }

        private bool DepartmentExists(int id)
        {
            return _context.Departments.Any(e => e.DepartmentId == id);
        }


    
        public async Task<IActionResult> Locations(string searchString)
        {
            var locations = from l in _context.Locations
                            select l;

            if (!string.IsNullOrEmpty(searchString))
            {
                ViewData["CurrentFilter"] = searchString;
                locations = locations.Where(l => l.LocationName.Contains(searchString));
            }

            return View(await locations.ToListAsync());
        }

        
        public async Task<IActionResult> DetailsLocation(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var location = await _context.Locations
                .FirstOrDefaultAsync(m => m.LocationId == id);
            if (location == null)
            {
                return NotFound();
            }

            return View(location);
        }

    
        public IActionResult CreateLocation()
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLocation([Bind("LocationId,LocationName,Address")] Location location)
        {
           
            ModelState.Remove("Personeller"); 

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(location);
                    Console.WriteLine($"DEBUG: Lokasyon objesi eklendi (henüz kaydedilmedi): Name={location.LocationName}, Address={location.Address}");
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"DEBUG: Lokasyon başarıyla kaydedildi: Name={location.LocationName}");

                    TempData["SuccessMessage"] = "Konum başarıyla eklendi.";
                    return RedirectToAction(nameof(Locations));
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
                {
                    Console.WriteLine($"HATA (DbUpdateException): Konum eklenirken bir veritabanı hatası oluştu. Mesaj: {dbEx.Message}");
                    if (dbEx.InnerException != null)
                    {
                        Console.WriteLine($"İç Hata Mesajı: {dbEx.InnerException.Message}");
                    }
                    ModelState.AddModelError(string.Empty, "Konum eklenirken bir veritabanı hatası oluştu. Lütfen benzersiz bir isim kullandığınızdan emin olun.");
                    TempData["ErrorMessage"] = "Konum eklenirken bir hata oluştu: Veritabanı problemi.";
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"HATA (Genel Exception): Konum eklenirken beklenmeyen bir hata oluştu. Mesaj: {ex.Message}");
                    if (ex.InnerException != null)
                    {
                        Console.WriteLine($"Genel İç Hata Mesajı: {ex.InnerException.Message}");
                    }
                    ModelState.AddModelError(string.Empty, "Konum eklenirken beklenmeyen bir hata oluştu.");
                    TempData["ErrorMessage"] = "Konum eklenirken beklenmeyen bir hata oluştu.";
                }
            }
          
            return View(location);
        }


   
        public async Task<IActionResult> EditLocation(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var location = await _context.Locations.FindAsync(id);
            if (location == null)
            {
                return NotFound();
            }
            return View(location);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditLocation(int id, [Bind("LocationId,LocationName")] Location location)
        {
            if (id != location.LocationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(location);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Konum başarıyla güncellendi!";
                    return RedirectToAction(nameof(Locations));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LocationExists(location.LocationId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Konum güncellenirken bir hata oluştu: {ex.Message}");
                    TempData["ErrorMessage"] = "Konum güncellenirken bir hata oluştu. Lütfen tekrar deneyin.";
                }
            }
            return View(location);
        }


        public async Task<IActionResult> DeleteLocation(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var location = await _context.Locations
                .FirstOrDefaultAsync(m => m.LocationId == id);
            if (location == null)
            {
                return NotFound();
            }

            // Konuma bağlı personel var mı kontrol et
            var hasRelatedPeople = await _context.People.AnyAsync(p => p.LocationId == id);
            if (hasRelatedPeople)
            {
                TempData["ErrorMessage"] = "Bu konuma bağlı personel olduğu için silinemez. Lütfen önce ilgili personelleri başka bir konuma taşıyın veya silin.";
                return RedirectToAction(nameof(Locations));
            }

            return View(location);
        }

        [HttpPost, ActionName("DeleteLocation")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteLocationConfirmed(int id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null)
            {
                TempData["ErrorMessage"] = "Silmeye çalıştığınız konum bulunamadı veya zaten silinmişti.";
                return RedirectToAction(nameof(Locations));
            }

     
            var hasRelatedPeople = await _context.People.AnyAsync(p => p.LocationId == id);
            if (hasRelatedPeople)
            {
                TempData["ErrorMessage"] = "Bu konuma bağlı personel olduğu için silinemez. Lütfen önce ilgili personelleri başka bir konuma taşıyın veya silin.";
                return RedirectToAction(nameof(Locations));
            }

            try
            {
                _context.Locations.Remove(location);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Konum başarıyla silindi!";
                return RedirectToAction(nameof(Locations));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"HATA: Konum silinirken bir hata oluştu: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = "Konum silinirken bir hata oluştu. Lütfen tekrar deneyin.";
                return RedirectToAction(nameof(DeleteLocation), new { id = id });
            }
        }

        private bool LocationExists(int id)
        {
            return _context.Locations.Any(e => e.LocationId == id);
        }
    }
}