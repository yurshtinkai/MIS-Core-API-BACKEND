using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    public class JobRequestApprovalHistory
    {
        [Key]
        public int ApprovalHistoryID { get; set; }
        public int JobRequestID { get; set; }
        public int ApprovedByPersonUserID { get; set; }
        public required string ApprovalStatus { get; set; } // 'approved', 'rejected'
        public string? Comments { get; set; }
        public DateTime ApprovedAt { get; set; }
        
        [ForeignKey("JobRequestID")]
        public virtual JobRequest? JobRequest { get; set; }
        
        [ForeignKey("ApprovedByPersonUserID")]
        public virtual PersonUser? ApprovedByPersonUser { get; set; }
    }
}
