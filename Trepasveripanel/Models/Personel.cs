
using System.ComponentModel.DataAnnotations.Schema; 

namespace Trepasveripanel.Models 
{
    public class Personel
    {
        [Column("person_id")] 
        public int PersonId { get; set; } 

        [Column("name")]
        public string Name { get; set; }

        [Column("extension")]
        public string Extension { get; set; }

        [Column("department_id")] 
        public int? DepartmentId { get; set; }
        public Department Department { get; set; } 

        [Column("location_id")] 
        public int? LocationId { get; set; } 
        public Location Location { get; set; } // Navigasyon özelliği
    }
}