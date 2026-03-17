using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    public class JobRequestAttachment
    {
        [Key]
        public int AttachmentID { get; set; }
        public int JobRequestID { get; set; }
        public required string FileName { get; set; }
        public required string FilePath { get; set; }
        public long? FileSize { get; set; }
        public string? FileType { get; set; }
        public int UploadedByPersonUserID { get; set; }
        public DateTime UploadedAt { get; set; }
        
        [ForeignKey("JobRequestID")]
        public virtual JobRequest? JobRequest { get; set; }
        
        [ForeignKey("UploadedByPersonUserID")]
        public virtual PersonUser? UploadedByPersonUser { get; set; }
    }
}
