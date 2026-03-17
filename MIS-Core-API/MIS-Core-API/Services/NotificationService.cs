using Microsoft.EntityFrameworkCore;
using MIS_Core_API.DB;
using MIS_Core_API.Models;
using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Services.Interfaces;
using MIS_Core_API.Utilities;
using MIS_Core_API.Utilities.Exceptions;

namespace MIS_Core_API.Services
{
    public class NotificationService : INotificationService
    {
        private readonly MISCoreDBContext _dbContext;

        public NotificationService(MISCoreDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ServiceResponse<List<NotificationVM>>> GetUserNotifications(int personUserID, bool unreadOnly = false)
        {
            var query = _dbContext.Notification
                .Include(n => n.Recipient).ThenInclude(r => r!.Person)
                .Include(n => n.Sender).ThenInclude(s => s!.Person)
                .Where(n => n.RecipientPersonUserID == personUserID && n.IsActive);

            if (unreadOnly)
            {
                query = query.Where(n => !n.IsRead);
            }

            var notifications = await query
                .OrderByDescending(n => n.DateCreated)
                .Take(50) // Limit to last 50 notifications
                .ToListAsync();

            var notificationVMs = notifications.Select(n => MapToViewModel(n)).ToList();

            return new ServiceResponse<List<NotificationVM>>
            {
                Success = true,
                Status = 200,
                Data = notificationVMs
            };
        }

        public async Task<ServiceResponse<NotificationVM>> GetNotificationById(int notificationID, int personUserID)
        {
            var notification = await _dbContext.Notification
                .Include(n => n.Recipient).ThenInclude(r => r!.Person)
                .Include(n => n.Sender).ThenInclude(s => s!.Person)
                .FirstOrDefaultAsync(n => n.NotificationID == notificationID && 
                                         n.RecipientPersonUserID == personUserID);

            if (notification == null)
                throw new NotFoundException(new ErrorResponse("Notification not found"));

            return new ServiceResponse<NotificationVM>
            {
                Success = true,
                Status = 200,
                Data = MapToViewModel(notification)
            };
        }

        public async Task<ServiceResponse<int>> GetUnreadCount(int personUserID)
        {
            var count = await _dbContext.Notification
                .CountAsync(n => n.RecipientPersonUserID == personUserID && 
                               !n.IsRead && 
                               n.IsActive);

            return new ServiceResponse<int>
            {
                Success = true,
                Status = 200,
                Data = count
            };
        }

        public async Task<ServiceResponse<NotificationVM>> CreateNotification(CreateNotificationDTO dto)
        {
            var notification = new Notification
            {
                RecipientPersonUserID = dto.RecipientPersonUserID,
                SenderPersonUserID = dto.SenderPersonUserID,
                NotificationType = dto.NotificationType,
                Title = dto.Title,
                Message = dto.Message,
                RelatedEntityType = dto.RelatedEntityType,
                RelatedEntityID = dto.RelatedEntityID,
                ActionUrl = dto.ActionUrl,
                Priority = dto.Priority,
                IsRead = false,
                DateCreated = DateTime.Now,
                IsActive = true
            };

            _dbContext.Notification.Add(notification);
            await _dbContext.SaveChangesAsync();

            // Reload with navigation properties
            var createdNotification = await _dbContext.Notification
                .Include(n => n.Recipient).ThenInclude(r => r!.Person)
                .Include(n => n.Sender).ThenInclude(s => s!.Person)
                .FirstAsync(n => n.NotificationID == notification.NotificationID);

            return new ServiceResponse<NotificationVM>
            {
                Success = true,
                Status = 201,
                Data = MapToViewModel(createdNotification),
                Message = "Notification created successfully"
            };
        }

        public async Task<ServiceResponse<bool>> MarkAsRead(int notificationID, int personUserID)
        {
            var notification = await _dbContext.Notification
                .FirstOrDefaultAsync(n => n.NotificationID == notificationID && 
                                         n.RecipientPersonUserID == personUserID);

            if (notification == null)
                throw new NotFoundException(new ErrorResponse("Notification not found"));

            if (!notification.IsRead)
            {
                notification.IsRead = true;
                notification.DateRead = DateTime.Now;
                await _dbContext.SaveChangesAsync();
            }

            return new ServiceResponse<bool>
            {
                Success = true,
                Status = 200,
                Data = true,
                Message = "Notification marked as read"
            };
        }

        public async Task<ServiceResponse<bool>> MarkAllAsRead(int personUserID)
        {
            var unreadNotifications = await _dbContext.Notification
                .Where(n => n.RecipientPersonUserID == personUserID && !n.IsRead)
                .ToListAsync();

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
                notification.DateRead = DateTime.Now;
            }

            await _dbContext.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Success = true,
                Status = 200,
                Data = true,
                Message = $"{unreadNotifications.Count} notifications marked as read"
            };
        }

        public async Task<ServiceResponse<bool>> DeleteNotification(int notificationID, int personUserID)
        {
            var notification = await _dbContext.Notification
                .FirstOrDefaultAsync(n => n.NotificationID == notificationID && 
                                         n.RecipientPersonUserID == personUserID);

            if (notification == null)
                throw new NotFoundException(new ErrorResponse("Notification not found"));

            notification.IsActive = false;
            await _dbContext.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Success = true,
                Status = 200,
                Data = true,
                Message = "Notification deleted successfully"
            };
        }

        // Helper methods for job request notifications
        public async Task NotifyJobRequestSubmitted(int jobRequestID, int requesterPersonUserID)
        {
            var jobRequest = await _dbContext.JobRequest
                .Include(jr => jr.RequestedByPersonUser).ThenInclude(pu => pu!.Person)
                .Include(jr => jr.Category)
                .FirstOrDefaultAsync(jr => jr.JobRequestID == jobRequestID);

            if (jobRequest == null) return;

            // Notify all admins (sysAdmin, itStaff, itHead)
            var adminPersonUserIDs = await _dbContext.PersonUser
                .Include(pu => pu.User).ThenInclude(u => u!.UserRoles).ThenInclude(ur => ur.Role)
                .Where(pu => pu.User!.UserRoles.Any(ur => 
                    ur.Role!.RoleCode == "sysAdmin" || 
                    ur.Role!.RoleCode == "itStaff" || 
                    ur.Role!.RoleCode == "itHead"))
                .Select(pu => pu.PersonUserID)
                .ToListAsync();

            var requesterName = jobRequest.RequestedByPersonUser?.Person != null
                ? $"{jobRequest.RequestedByPersonUser.Person.FirstName} {jobRequest.RequestedByPersonUser.Person.LastName}"
                : "Unknown";

            var requestTitle = jobRequest.RequestTitle ?? jobRequest.Category?.CategoryName ?? "Request";

            foreach (var adminPersonUserID in adminPersonUserIDs)
            {
                await CreateNotification(new CreateNotificationDTO
                {
                    RecipientPersonUserID = adminPersonUserID,
                    SenderPersonUserID = requesterPersonUserID,
                    NotificationType = "JobRequest",
                    Title = "New request submitted",
                    Message = $"{requestTitle} (#{jobRequest.RequestNumber}) submitted by {requesterName}",
                    RelatedEntityType = "JobRequest",
                    RelatedEntityID = jobRequestID,
                    ActionUrl = $"/dashboard/requests/{jobRequestID}",
                    Priority = "High"
                });
            }
        }

        public async Task NotifyJobRequestApproved(int jobRequestID, int approverPersonUserID)
        {
            var jobRequest = await _dbContext.JobRequest
                .FirstOrDefaultAsync(jr => jr.JobRequestID == jobRequestID);

            if (jobRequest == null) return;

            await CreateNotification(new CreateNotificationDTO
            {
                RecipientPersonUserID = jobRequest.RequestedByPersonUserID,
                SenderPersonUserID = approverPersonUserID,
                NotificationType = "JobRequest",
                Title = "Request Approved",
                Message = $"Your request #{jobRequest.RequestNumber} has been approved",
                RelatedEntityType = "JobRequest",
                RelatedEntityID = jobRequestID,
                ActionUrl = $"/user/requests/{jobRequestID}",
                Priority = "High"
            });
        }

        public async Task NotifyJobRequestRejected(int jobRequestID, int rejectorPersonUserID, string reason)
        {
            var jobRequest = await _dbContext.JobRequest
                .FirstOrDefaultAsync(jr => jr.JobRequestID == jobRequestID);

            if (jobRequest == null) return;

            await CreateNotification(new CreateNotificationDTO
            {
                RecipientPersonUserID = jobRequest.RequestedByPersonUserID,
                SenderPersonUserID = rejectorPersonUserID,
                NotificationType = "JobRequest",
                Title = "Request Rejected",
                Message = $"Your request #{jobRequest.RequestNumber} has been rejected. Reason: {reason}",
                RelatedEntityType = "JobRequest",
                RelatedEntityID = jobRequestID,
                ActionUrl = $"/user/requests/{jobRequestID}",
                Priority = "High"
            });
        }

        public async Task NotifyJobRequestAssigned(int jobRequestID, int assignedToPersonUserID)
        {
            var jobRequest = await _dbContext.JobRequest
                .FirstOrDefaultAsync(jr => jr.JobRequestID == jobRequestID);

            if (jobRequest == null) return;

            await CreateNotification(new CreateNotificationDTO
            {
                RecipientPersonUserID = assignedToPersonUserID,
                SenderPersonUserID = null,
                NotificationType = "JobRequest",
                Title = "Request Assigned to You",
                Message = $"Request #{jobRequest.RequestNumber} has been assigned to you",
                RelatedEntityType = "JobRequest",
                RelatedEntityID = jobRequestID,
                ActionUrl = $"/dashboard/requests/{jobRequestID}",
                Priority = "Normal"
            });
        }

        public async Task NotifyJobRequestStatusChanged(int jobRequestID, string newStatus)
        {
            var jobRequest = await _dbContext.JobRequest
                .FirstOrDefaultAsync(jr => jr.JobRequestID == jobRequestID);

            if (jobRequest == null) return;

            await CreateNotification(new CreateNotificationDTO
            {
                RecipientPersonUserID = jobRequest.RequestedByPersonUserID,
                SenderPersonUserID = null,
                NotificationType = "JobRequest",
                Title = "Request Status Updated",
                Message = $"Request #{jobRequest.RequestNumber} status changed to {newStatus}",
                RelatedEntityType = "JobRequest",
                RelatedEntityID = jobRequestID,
                ActionUrl = $"/user/requests/{jobRequestID}",
                Priority = "Normal"
            });
        }

        public async Task NotifyJobRequestCompleted(int jobRequestID)
        {
            var jobRequest = await _dbContext.JobRequest
                .FirstOrDefaultAsync(jr => jr.JobRequestID == jobRequestID);

            if (jobRequest == null) return;

            await CreateNotification(new CreateNotificationDTO
            {
                RecipientPersonUserID = jobRequest.RequestedByPersonUserID,
                SenderPersonUserID = null,
                NotificationType = "JobRequest",
                Title = "Request Completed",
                Message = $"Your request #{jobRequest.RequestNumber} has been completed",
                RelatedEntityType = "JobRequest",
                RelatedEntityID = jobRequestID,
                ActionUrl = $"/user/requests/{jobRequestID}",
                Priority = "High"
            });
        }

        private NotificationVM MapToViewModel(Notification notification)
        {
            var recipientName = notification.Recipient?.Person != null
                ? $"{notification.Recipient.Person.FirstName} {notification.Recipient.Person.LastName}"
                : "Unknown";

            var senderName = notification.Sender?.Person != null
                ? $"{notification.Sender.Person.FirstName} {notification.Sender.Person.LastName}"
                : "System";

            return new NotificationVM
            {
                NotificationID = notification.NotificationID,
                RecipientPersonUserID = notification.RecipientPersonUserID,
                RecipientName = recipientName,
                SenderPersonUserID = notification.SenderPersonUserID,
                SenderName = senderName,
                NotificationType = notification.NotificationType,
                Title = notification.Title,
                Message = notification.Message,
                RelatedEntityType = notification.RelatedEntityType,
                RelatedEntityID = notification.RelatedEntityID,
                IsRead = notification.IsRead,
                DateCreated = notification.DateCreated,
                DateRead = notification.DateRead,
                ActionUrl = notification.ActionUrl,
                Priority = notification.Priority,
                TimeAgo = GetTimeAgo(notification.DateCreated)
            };
        }

        private string GetTimeAgo(DateTime dateTime)
        {
            var timeSpan = DateTime.Now - dateTime;

            if (timeSpan.TotalMinutes < 1)
                return "Just now";
            if (timeSpan.TotalMinutes < 60)
                return $"{(int)timeSpan.TotalMinutes}m ago";
            if (timeSpan.TotalHours < 24)
                return $"{(int)timeSpan.TotalHours}h ago";
            if (timeSpan.TotalDays < 7)
                return $"{(int)timeSpan.TotalDays}d ago";
            if (timeSpan.TotalDays < 30)
                return $"{(int)(timeSpan.TotalDays / 7)}w ago";
            
            return dateTime.ToString("MMM dd, yyyy");
        }
    }
}
