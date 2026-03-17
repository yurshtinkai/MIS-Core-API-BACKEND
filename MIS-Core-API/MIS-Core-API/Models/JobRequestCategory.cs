using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models
{
    public class JobRequestCategory
    {
        [Key]
        public int CategoryID { get; set; }
        public required string CategoryName { get; set; }
        public required string CategoryCode { get; set; }
        public string? Description { get; set; }
        public int SortOrder { get; set; }
        public bool? IsActive { get; set; }
    }
}
