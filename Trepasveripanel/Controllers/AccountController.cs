using Microsoft.AspNetCore.Mvc;
using Trepasveripanel.Data; 
using Trepasveripanel.Models; 
using System.Threading.Tasks; 
using Microsoft.EntityFrameworkCore; 
using System.Security.Claims; 
using Microsoft.AspNetCore.Authentication; 
using Microsoft.AspNetCore.Authentication.Cookies; 
using BCrypt.Net; // Şifre hashleme ve doğrulama için

namespace Trepasveripanel.Controllers
{
    public class AccountController : Controller
    {
        private readonly TrepasDbContext _context; // Veritabanı bağlamını tutacak 

        
        // ASP.NET Core, TrepasDbContext'i otomatik olarak buraya sağlayacak.
        public AccountController(TrepasDbContext context)
        {
            _context = context; 
        }

        [HttpGet] // Bu metodun HTTP GET istekleri için olduğunu belirtir
        public IActionResult Login()
        {
            
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Dashboard", "Admin"); 
            }
            return View(); 
        }


        [HttpPost] // Bu metodun HTTP POST istekleri için olduğunu belirtir (form gönderimi)
        [ValidateAntiForgeryToken] // CSRF saldırılarına karşı koruma sağlar
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            
            if (ModelState.IsValid)
            {
                // 2. Kullanıcıyı Veritabanında Ara:
             
                var adminUser = await _context.AdminUsers
                                              .FirstOrDefaultAsync(u => u.Username == model.Username);

                // 3. Kullanıcı Bulunamadıysa:
                if (adminUser == null)
                {
                   
                    ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre.");
                    return View(model); // Aynı giriş sayfasını modeldeki hata mesajıyla tekrar göster
                }

                // 4. Şifreyi Doğrula (BCrypt.Net kullanarak):
                
                if (!BCrypt.Net.BCrypt.Verify(model.Password, adminUser.HashedPassword))
                {
                    ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre.");
                    return View(model); // Aynı giriş sayfasını modeldeki hata mesajıyla tekrar göster
                }

                // 5. Şifre Doğruysa: Kimlik Doğrulama Taleplerini (Claims) Oluştur
   
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, adminUser.Username), // Kullanıcı adını bir talep olarak ekle
                    new Claim(ClaimTypes.Role, "Admin") 
                                                        
                };

                // 6. Kimlik Doğrulama Kimliğini Oluştur:
               
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // 7. Kimlik Doğrulama Özelliklerini Ayarla:
                
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe // LoginViewModel'ınızdaki RememberMe değerine göre ayarlanır
                };

                // 8. Kullanıcıyı Sisteme Giriş Yap (Çerez Oluşturma):
               
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme, // Hangi kimlik doğrulama şemasını kullanacağımızı belirtiyoruz (Çerez)
                    new ClaimsPrincipal(claimsIdentity), // Oluşturduğumuz kimlik prensibini veriyoruz
                    authProperties);

                // 9. Başarılı Giriş Sonrası Yönlendirme:
              
                return RedirectToAction("Dashboard", "Admin");
            }

           
            return View(model);
        }


        [HttpPost] 
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> Logout()
        {
           
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            
            return RedirectToAction("Login", "Account");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}