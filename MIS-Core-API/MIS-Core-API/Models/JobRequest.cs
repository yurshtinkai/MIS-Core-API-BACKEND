using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    public class JobRequest
    {
        [Key]
        public int JobRequestID { get; set; }
        
        public required string RequestNumber { get; set; }
        public required string RequestTitle { get; set; }
        public required string RequestDescription { get; set; }
        
        // Requester Information
        public int RequestedByPersonUserID { get; set; }
        public int DepartmentID { get; set; }
        public int? DivisionID { get; set; }
        
        // Assignment
        public int? AssignedToPersonUserID { get; set; }
        public DateTime? DateAssigned { get; set; }
        
        // Classification
        public int CategoryID { get; set; }
        public int PriorityID { get; set; }
        public int StatusID { get; set; }
        
        // Dates
        public DateTime DateCreated { get; set; }
        public DateTime? DateUpdated { get; set; }
        public DateTime? DateStarted { get; set; }
        public DateTime? DateCompleted { get; set; }
        public DateTime? TargetCompletionDate { get; set; }
        
        // Additional Information
        public string? Remarks { get; set; }
        public string? ActionTaken { get; set; }
        public string? PhotoProof { get; set; }
        
        // Navigation Properties
        [ForeignKey("RequestedByPersonUserID")]
        public virtual PersonUser? RequestedByPersonUser { get; set; }
        
        [ForeignKey("AssignedToPersonUserID")]
        public virtual PersonUser? AssignedToPersonUser { get; set; }
        
        [ForeignKey("DepartmentID")]
        public virtual Department? Department { get; set; }
        
        [ForeignKey("DivisionID")]
        public virtual Division? Division { get; set; }
        
        [ForeignKey("CategoryID")]
        public virtual JobRequestCategory? Category { get; set; }
        
        [ForeignKey("PriorityID")]
        public virtual JobRequestPriority? Priority { get; set; }
        
        [ForeignKey("StatusID")]
        public virtual JobRequestStatus? Status { get; set; }
    }
}
