using System.ComponentModel.DataAnnotations; 

namespace Trepasveripanel.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz.")] 
        public string Username { get; set; } 

        [Required(ErrorMessage = "Şifre boş bırakılamaz.")] 
        [DataType(DataType.Password)] // Bu, bir şifre alanı olduğunu belirtir (tarayıcılarda gizli giriş sağlar)
        public string Password { get; set; } 

        [Display(Name = "Beni Hatırla")] // UI'da görünen adı belirler
        public bool RememberMe { get; set; } // Kullanıcının oturumunun kalıcı olup olmayacağını belirler
    }
}