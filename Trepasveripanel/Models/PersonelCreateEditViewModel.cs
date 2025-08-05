using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering; 
using System.Collections.Generic; 

namespace Trepasveripanel.Models 
{
    public class PersonelCreateEditViewModel
    {
        public int PersonId { get; set; } 

        [Required(ErrorMessage = "Ad Soyad boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
        [Display(Name = "Ad Soyad")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Dahili No boş bırakılamaz.")]
        [StringLength(10, ErrorMessage = "Dahili No en fazla 10 karakter olabilir.")]
        [Display(Name = "Dahili No")]
        public string Extension { get; set; }

        [Required(ErrorMessage = "Departman seçimi zorunludur.")]
        [Display(Name = "Departman")]
        public int DepartmentId { get; set; }

        [Required(ErrorMessage = "Konum seçimi zorunludur.")]
        [Display(Name = "Konum")]
        public int LocationId { get; set; }

        
        public IEnumerable<SelectListItem> Departmanlar { get; set; }
        public IEnumerable<SelectListItem> Konumlar { get; set; }
    }
}