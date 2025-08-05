using System.ComponentModel.DataAnnotations;

namespace Trepasveripanel.Models
{
    public class AdminUser
    {
        public int Id { get; set; } 

        [Required(ErrorMessage = "Kullanıcı adı boş bırakılamaz.")] 
        [StringLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir.")] 
        public string Username { get; set; } 

        [Required(ErrorMessage = "Şifre boş bırakılamaz.")] 
        [StringLength(255, ErrorMessage = "Şifre hash'i çok uzun.")]
        public string HashedPassword { get; set; } // Yöneticinin şifresinin hash'lenmiş hali

       
        [Required(ErrorMessage = "Rol boş bırakılamaz.")] 
        [StringLength(50, ErrorMessage = "Rol en fazla 50 karakter olabilir.")] 
        public string Role { get; set; } = "Admin"; 
    }
}