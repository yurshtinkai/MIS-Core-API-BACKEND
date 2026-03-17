using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    [Table("ExternalOffice")]
    public class Externaloffice
    {
        [Key]       
        public int ExternalofficeID { get; set; }

        [Required]
        public required string OfficeName { get; set; }

        public string? ContactPerson { get; set; }

        public string? ContactNo { get; set; }

        public string? EmailAddress { get; set; }

        public bool IsActive { get; set; }
    }
}
