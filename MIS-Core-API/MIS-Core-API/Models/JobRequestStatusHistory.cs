using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    public class JobRequestStatusHistory
    {
        [Key]
        public int StatusHistoryID { get; set; }
        public int JobRequestID { get; set; }
        public int? PreviousStatusID { get; set; }
        public int NewStatusID { get; set; }
        public int ChangedByPersonUserID { get; set; }
        public DateTime ChangedAt { get; set; }
        public string? Comments { get; set; }
        
        [ForeignKey("JobRequestID")]
        public virtual JobRequest? JobRequest { get; set; }
        
        [ForeignKey("PreviousStatusID")]
        public virtual JobRequestStatus? PreviousStatus { get; set; }
        
        [ForeignKey("NewStatusID")]
        public virtual JobRequestStatus? NewStatus { get; set; }
        
        [ForeignKey("ChangedByPersonUserID")]
        public virtual PersonUser? ChangedByPersonUser { get; set; }
    }
}
