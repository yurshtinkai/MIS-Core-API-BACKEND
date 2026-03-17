using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models
{
    public class School
    {

        [Key]
        public int SchoolID { get; set; }
        public required string SchoolName { get; set; }
        public required string SchoolCode { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactNo { get; set; }
        public string? EmailAddress { get; set; }
        public bool IsActive { get; set; }
    }
}
