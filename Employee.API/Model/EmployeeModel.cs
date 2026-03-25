using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.API.Model
{
    [Table("employeeTble")]
    public class EmployeeModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int employeeId { get; set; }
        [Required, MaxLength(50)]
        public string name { get; set; } = string.Empty;
        [Required, MaxLength(10),MinLength(10)]
        public string contact { get; set; }= string.Empty;
    
        public string email { get; set; }=string.Empty;
        public string city { get; set; } = string.Empty;
        public string state { get; set; }=string.Empty ;
        public string pincode { get; set; } = string.Empty;
        public string altcontactNo { get; set; } = string.Empty;
        public string address { get; set; } = string.Empty;
        public int designationId { get; set; }
        public DateTime createdDate { get; set; }
        public DateTime modifiedDate { get; set; }
        public String role { get; set; } = string.Empty; 


    }
    public class LoginDto
    {
        [Required]

        public string email { get; set; }
        [Required]
        public string contactno { get; set; }
       
    }
}
