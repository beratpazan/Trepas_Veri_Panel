using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema;

namespace Trepasveripanel.Models
{
    public class Location
    {
        [Key]
        [Column("location_id")]
        public int LocationId { get; set; }

        [Required(ErrorMessage = "Konum Adı zorunludur.")] 
        [Column("location_name")]
        public string LocationName { get; set; }

        [Required(ErrorMessage = "Adres zorunludur.")] 
        [Column("address")]
        public string Address { get; set; }

        public ICollection<Personel> Personeller { get; set; }
    }
}