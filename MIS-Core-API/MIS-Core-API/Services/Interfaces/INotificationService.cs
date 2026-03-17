using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface INotificationService
    {
        Task<ServiceResponse<List<NotificationVM>>> GetUserNotifications(int personUserID, bool unreadOnly = false);
        Task<ServiceResponse<NotificationVM>> GetNotificationById(int notificationID, int personUserID);
        Task<ServiceResponse<int>> GetUnreadCount(int personUserID);
        Task<ServiceResponse<NotificationVM>> CreateNotification(CreateNotificationDTO dto);
        Task<ServiceResponse<bool>> MarkAsRead(int notificationID, int personUserID);
        Task<ServiceResponse<bool>> MarkAllAsRead(int personUserID);
        Task<ServiceResponse<bool>> DeleteNotification(int notificationID, int personUserID);
        
        // Helper methods for creating job request notifications
        Task NotifyJobRequestSubmitted(int jobRequestID, int requesterPersonUserID);
        Task NotifyJobRequestApproved(int jobRequestID, int approverPersonUserID);
        Task NotifyJobRequestRejected(int jobRequestID, int rejectorPersonUserID, string reason);
        Task NotifyJobRequestAssigned(int jobRequestID, int assignedToPersonUserID);
        Task NotifyJobRequestStatusChanged(int jobRequestID, string newStatus);
        Task NotifyJobRequestCompleted(int jobRequestID);
    }
}
