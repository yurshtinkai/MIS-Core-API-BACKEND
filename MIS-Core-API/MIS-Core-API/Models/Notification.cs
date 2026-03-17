using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    public class Notification
    {
        [Key]
        public int NotificationID { get; set; }
        
        public int RecipientPersonUserID { get; set; }
        public int? SenderPersonUserID { get; set; }
        
        [Required]
        [MaxLength(50)]
        public required string NotificationType { get; set; }
        
        [Required]
        [MaxLength(200)]
        public required string Title { get; set; }
        
        [Required]
        [MaxLength(1000)]
        public required string Message { get; set; }
        
        [MaxLength(50)]
        public string? RelatedEntityType { get; set; }
        
        public int? RelatedEntityID { get; set; }
        
        public bool IsRead { get; set; } = false;
        
        public DateTime DateCreated { get; set; } = DateTime.Now;
        
        public DateTime? DateRead { get; set; }
        
        [MaxLength(500)]
        public string? ActionUrl { get; set; }
        
        [MaxLength(20)]
        public string Priority { get; set; } = "Normal";
        
        public bool IsActive { get; set; } = true;
        
        // Navigation Properties
        [ForeignKey("RecipientPersonUserID")]
        public virtual PersonUser? Recipient { get; set; }
        
        [ForeignKey("SenderPersonUserID")]
        public virtual PersonUser? Sender { get; set; }
    }
}
