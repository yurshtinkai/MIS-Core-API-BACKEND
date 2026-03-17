using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models
{
    public class Person
    {
        [Key]
        public int PersonID { get; set; }
        public required string LastName { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? Gender { get; set; }
        public int? Age { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? CellphoneNo { get; set; }
        public string? EmailAddress { get; set; }
        public string? PhotoFile { get; set; }
        public bool? IsActive { get; set; }

        // Navigation properties
        public virtual ICollection<PersonDepartment> PersonDepartments { get; set; } = new List<PersonDepartment>();
    }
}