using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema;

namespace Trepasveripanel.Models
{
    public class Department
    {
        [Key] 
        [Column("department_id")]
        public int DepartmentId { get; set; }

        [Column("department_name")]
        public string DepartmentName { get; set; }

        public ICollection<Personel> Personeller { get; set; }
    }
}