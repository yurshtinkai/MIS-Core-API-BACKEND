namespace MIS_Core_API.Models.ViewModels
{
    public class JobRequestVM
    {
        public int JobRequestID { get; set; }
        public string RequestNumber { get; set; } = string.Empty;
        public string RequestTitle { get; set; } = string.Empty;
        public string RequestDescription { get; set; } = string.Empty;
        
        // Requester Info
        public int RequestedBy { get; set; }
        public string? RequesterName { get; set; }
        public string? RequesterEmail { get; set; }
        
        // Assignment
        public int? AssignedTo { get; set; }
        public string? AssigneeName { get; set; }
        
        // Department/Division
        public int DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public int? DivisionID { get; set; }
        public string? DivisionName { get; set; }
        
        // Category
        public int CategoryID { get; set; }
        public string? CategoryName { get; set; }
        
        // Priority
        public int PriorityID { get; set; }
        public string? PriorityName { get; set; }
        public string? PriorityColor { get; set; }
        
        // Status
        public int StatusID { get; set; }
        public string? StatusName { get; set; }
        public string? StatusCode { get; set; }
        public string? StatusColor { get; set; }
        
        // Dates
        public DateTime DateCreated { get; set; }
        public DateTime? DateUpdated { get; set; }
        public DateTime? DateAssigned { get; set; }
        public DateTime? DateStarted { get; set; }
        public DateTime? DateCompleted { get; set; }
        public DateTime? TargetCompletionDate { get; set; }
        
        // Additional
        public string? Remarks { get; set; }
        public string? ActionTaken { get; set; }
        public string? PhotoProof { get; set; }
        
        // Related Data
        public List<AttachmentVM>? Attachments { get; set; }
        public List<StatusHistoryVM>? StatusHistory { get; set; }
    }

    public class AttachmentVM
    {
        public int AttachmentID { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public long? FileSize { get; set; }
        public string? FileType { get; set; }
        public DateTime UploadedAt { get; set; }
    }

    public class StatusHistoryVM
    {
        public int StatusHistoryID { get; set; }
        public int? PreviousStatusID { get; set; }
        public string? PreviousStatusName { get; set; }
        public int NewStatusID { get; set; }
        public string? NewStatusName { get; set; }
        public int ChangedByUserID { get; set; }
        public string? ChangedByUserName { get; set; }
        public DateTime ChangedAt { get; set; }
        public string? Comments { get; set; }
    }

    public class DashboardStatsVM
    {
        public int OpenRequests { get; set; }
        public int PendingApprovals { get; set; }
        public decimal AvgTurnaroundDays { get; set; }
        public int CompletedThisMonth { get; set; }
        public int OverdueRequests { get; set; }
        public List<StatusCountVM> ByStatus { get; set; } = new();
        public List<PriorityCountVM> ByPriority { get; set; } = new();
    }

    public class StatusCountVM
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class PriorityCountVM
    {
        public string Priority { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class UserDashboardStatsVM
    {
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int CompletedRequests { get; set; }
    }
}
