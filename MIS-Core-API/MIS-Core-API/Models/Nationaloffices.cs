using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    [Table("NationalOffice")]
    public class NationalOffice
    {
        [Key]
        public int NationalOfficeID { get; set; }

        [Required]
        public required string OfficeName { get; set; }
        public string? OfficeHead { get; set; }
        public string? OfficeCode { get; set; }
        public bool IsActive { get; set; } 
    }
}