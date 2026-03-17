using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models
{
    public class JobRequestPriority
    {
        [Key]
        public int PriorityID { get; set; }
        public required string PriorityName { get; set; }
        public required string PriorityCode { get; set; }
        public int PriorityLevel { get; set; }
        public string? Color { get; set; }
        public int TargetResponseHours { get; set; }
        public int TargetResolutionHours { get; set; }
        public bool? IsActive { get; set; }
    }
}
