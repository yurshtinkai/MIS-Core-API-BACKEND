using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    [Table("Division")]
    public class Division
    {
        [Key]
        public int DivisionID { get; set; }

        [Required]
        public required string DivisionName { get; set; }

        public string? DivisionHead { get; set; }

        public int DepartmentID { get; set; }

        public bool IsActive { get; set; }

        [ForeignKey("DepartmentID")]
        public virtual Department? Department { get; set; }
    }
}