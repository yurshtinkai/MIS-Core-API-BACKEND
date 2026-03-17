using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models
{
    public class JobRequestStatus
    {
        [Key]
        public int StatusID { get; set; }
        public required string StatusName { get; set; }
        public required string StatusCode { get; set; }
        public string? StatusGroup { get; set; }
        public string? Color { get; set; }
        public bool? IsTerminal { get; set; }
        public int SortOrder { get; set; }
        public bool? IsActive { get; set; }
    }
}
