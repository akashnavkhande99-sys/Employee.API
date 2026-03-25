using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.API.Model
{
    [Table("dapartTbl")]
    public class Department
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int departmentid { get; set; }
        [Required,MaxLength(50)]
        public string dapartName { get; set; }=string.Empty;        
        public bool isActive { get; set; }
    }
}
