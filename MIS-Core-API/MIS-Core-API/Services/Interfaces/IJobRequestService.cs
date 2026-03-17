using Microsoft.AspNetCore.Http;
using MIS_Core_API.Models;
using MIS_Core_API.Models.DataTransferObjects;
using MIS_Core_API.Models.ViewModels;
using MIS_Core_API.Utilities;

namespace MIS_Core_API.Services.Interfaces
{
    public interface IJobRequestService
    {
        // Job Request CRUD
        Task<ServiceResponse<List<JobRequestVM>>> GetAllJobRequests(string? statusCode = null, int? priorityID = null, int? categoryID = null, int? departmentID = null);
        Task<ServiceResponse<List<JobRequestVM>>> GetMyJobRequests(int personUserID);
        Task<ServiceResponse<JobRequestVM>> GetJobRequestById(int jobRequestID);
        Task<ServiceResponse<JobRequestVM>> CreateJobRequest(CreateJobRequestDTO dto, int requestedByPersonUserID);
        Task<ServiceResponse<JobRequestVM>> UpdateJobRequest(int jobRequestID, UpdateJobRequestDTO dto);
        Task<ServiceResponse<JobRequestVM>> AssignJobRequest(int jobRequestID, AssignJobRequestDTO dto);
        Task<ServiceResponse<JobRequestVM>> UpdateJobRequestStatus(int jobRequestID, UpdateJobRequestStatusDTO dto, int changedByPersonUserID);
        Task<ServiceResponse<bool>> DeleteJobRequest(int jobRequestID);
        Task<ServiceResponse<string>> UploadAttachment(int jobRequestID, IFormFile file);
        
        // Approvals
        Task<ServiceResponse<List<JobRequestVM>>> GetPendingApprovals();
        Task<ServiceResponse<JobRequestVM>> ApproveJobRequest(int jobRequestID, ApproveRejectJobRequestDTO dto, int approvedByPersonUserID);
        Task<ServiceResponse<JobRequestVM>> RejectJobRequest(int jobRequestID, ApproveRejectJobRequestDTO dto, int rejectedByPersonUserID);
        
        // Reference Data
        Task<ServiceResponse<List<JobRequestCategory>>> GetCategories();
        Task<ServiceResponse<List<JobRequestPriority>>> GetPriorities();
        Task<ServiceResponse<List<JobRequestStatus>>> GetStatuses();
        
        // Dashboard
        Task<ServiceResponse<DashboardStatsVM>> GetDashboardStats();
        Task<ServiceResponse<UserDashboardStatsVM>> GetUserDashboardStats(int personUserID);
    }
}
