namespace MIS_Core_API.Models.ViewModels
{
    public class NotificationVM
    {
        public int NotificationID { get; set; }
        public int RecipientPersonUserID { get; set; }
        public string? RecipientName { get; set; }
        public int? SenderPersonUserID { get; set; }
        public string? SenderName { get; set; }
        public string NotificationType { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? RelatedEntityType { get; set; }
        public int? RelatedEntityID { get; set; }
        public bool IsRead { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime? DateRead { get; set; }
        public string? ActionUrl { get; set; }
        public string Priority { get; set; } = "Normal";
        public string TimeAgo { get; set; } = string.Empty;
    }
}
