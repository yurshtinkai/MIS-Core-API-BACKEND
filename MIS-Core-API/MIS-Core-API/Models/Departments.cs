using System.ComponentModel.DataAnnotations;        

namespace MIS_Core_API.Models
{
    public class Department
    {
        [Key]
        public int DepartmentID { get; set; }
        [Required]
        public required string DepartmentName { get; set; }
        public string? DepartmentHead { get; set; }
        public string? DepartmentCode { get; set; } 
        public bool IsActive { get; set; }
    }
}