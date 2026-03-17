using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models.DataTransferObjects
{
    public class CreateNotificationDTO
    {
        [Required]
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
        
        [MaxLength(500)]
        public string? ActionUrl { get; set; }
        
        [MaxLength(20)]
        public string Priority { get; set; } = "Normal";
    }
}
