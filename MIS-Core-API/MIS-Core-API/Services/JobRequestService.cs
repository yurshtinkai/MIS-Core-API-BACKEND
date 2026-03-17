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
    public class JobRequestService : IJobRequestService
    {
        private readonly MISCoreDBContext _dbContext;
        private readonly INotificationService _notificationService;

        public JobRequestService(MISCoreDBContext context, INotificationService notificationService)
        {
            _dbContext = context;
            _notificationService = notificationService;
        }

        // Get all job requests with optional filters
        public async Task<ServiceResponse<List<JobRequestVM>>> GetAllJobRequests(
            string? statusCode = null, 
            int? priorityID = null, 
            int? categoryID = null, 
            int? departmentID = null)
        {
            var query = _dbContext.JobRequest
                .Include(jr => jr.RequestedByPersonUser).ThenInclude(pu => pu!.Person)
                .Include(jr => jr.AssignedToPersonUser).ThenInclude(pu => pu!.Person)
                .Include(jr => jr.Department)
                .Include(jr => jr.Division)
                .Include(jr => jr.Category)
                .Include(jr => jr.Priority)
                .Include(jr => jr.Status)
                .AsQueryable();

            // Convert status code to statusID if provided
            if (!string.IsNullOrEmpty(statusCode))
            {
                var statusEntity = await _dbContext.JobRequestStatus
                    .FirstOrDefaultAsync(s => s.StatusCode == statusCode.ToUpper());
                if (statusEntity != null)
                {
                    query = query.Where(jr => jr.StatusID == statusEntity.StatusID);
                }
            }
            
            if (priorityID.HasValue)
                query = query.Where(jr => jr.PriorityID == priorityID.Value);
            
            if (categoryID.HasValue)
                query = query.Where(jr => jr.CategoryID == categoryID.Value);
            
            if (departmentID.HasValue)
                query = query.Where(jr => jr.DepartmentID == departmentID.Value);

            var jobRequests = await query.OrderByDescending(jr => jr.DateCreated).ToListAsync();

            var jobRequestVMs = jobRequests.Select(jr => MapToViewModel(jr)).ToList();

            return new ServiceResponse<List<JobRequestVM>>
            {
                Success = true,
                Status = 200,
                Data = jobRequestVMs
            };
        }

        // Get current user's job requests
        public async Task<ServiceResponse<List<JobRequestVM>>> GetMyJobRequests(int personUserID)
        {
            var jobRequests = await _dbContext.JobRequest
                .Include(jr => jr.RequestedByPersonUser).ThenInclude(pu => pu!.Person)
                .Include(jr => jr.AssignedToPersonUser).ThenInclude(pu => pu!.Person)
                .Include(jr => jr.Department)
                .Include(jr => jr.Division)
                .Include(jr => jr.Category)
                .Include(jr => jr.Priority)
                .Include(jr => jr.Status)
                .Where(jr => jr.RequestedByPersonUserID == personUserID)
                .OrderByDescending(jr => jr.DateCreated)
                .ToListAsync();

            var jobRequestVMs = jobRequests.Select(jr => MapToViewModel(jr)).ToList();

            return new ServiceResponse<List<JobRequestVM>>
            {
                Success = true,
                Status = 200,
                Data = jobRequestVMs
            };
        }

        // Get single job request by ID
        public async Task<ServiceResponse<JobRequestVM>> GetJobRequestById(int jobRequestID)
        {
            var jobRequest = await _dbContext.JobRequest
                .Include(jr => jr.RequestedByPersonUser).ThenInclude(pu => pu!.Person)
                .Include(jr => jr.AssignedToPersonUser).ThenInclude(pu => pu!.Person)
                .Include(jr => jr.Department)
                .Include(jr => jr.Division)
                .Include(jr => jr.Category)
                .Include(jr => jr.Priority)
                .Include(jr => jr.Status)
                .FirstOrDefaultAsync(jr => jr.JobRequestID == jobRequestID);

            if (jobRequest == null)
                throw new NotFoundException(new ErrorResponse("Job request not found"));

            var jobRequestVM = MapToViewModel(jobRequest);

            // Load attachments
            var attachments = await _dbContext.JobRequestAttachment
                .Where(a => a.JobRequestID == jobRequestID)
                .ToListAsync();
            
            jobRequestVM.Attachments = attachments.Select(a => new AttachmentVM
            {
                AttachmentID = a.AttachmentID,
                FileName = a.FileName,
                FilePath = a.FilePath,
                FileSize = a.FileSize,
                FileType = a.FileType,
                UploadedAt = a.UploadedAt
            }).ToList();

            // Load status history
            var statusHistory = await _dbContext.JobRequestStatusHistory
                .Include(sh => sh.PreviousStatus)
                .Include(sh => sh.NewStatus)
                .Include(sh => sh.ChangedByPersonUser).ThenInclude(pu => pu!.Person)
                .Where(sh => sh.JobRequestID == jobRequestID)
                .OrderByDescending(sh => sh.ChangedAt)
                .ToListAsync();
            
            jobRequestVM.StatusHistory = statusHistory.Select(sh => new StatusHistoryVM
            {
                StatusHistoryID = sh.StatusHistoryID,
                PreviousStatusID = sh.PreviousStatusID,
                PreviousStatusName = sh.PreviousStatus?.StatusName,
                NewStatusID = sh.NewStatusID,
                NewStatusName = sh.NewStatus?.StatusName,
                ChangedByUserID = sh.ChangedByPersonUserID,
                ChangedByUserName = sh.ChangedByPersonUser?.Person != null 
                    ? $"{sh.ChangedByPersonUser.Person.FirstName} {sh.ChangedByPersonUser.Person.LastName}"
                    : null,
                ChangedAt = sh.ChangedAt,
                Comments = sh.Comments
            }).ToList();

            return new ServiceResponse<JobRequestVM>
            {
                Success = true,
                Status = 200,
                Data = jobRequestVM
            };
        }

        // Create new job request
        public async Task<ServiceResponse<JobRequestVM>> CreateJobRequest(CreateJobRequestDTO dto, int requestedByPersonUserID)
        {
            // Get pending approval status
            var pendingStatus = await _dbContext.JobRequestStatus
                .FirstOrDefaultAsync(s => s.StatusCode == "PENDING_APPROVAL");
            
            if (pendingStatus == null)
                throw new NotFoundException(new ErrorResponse("Pending approval status not found"));

            // Generate request number
            var requestNumber = await GenerateRequestNumber();

            var jobRequest = new JobRequest
            {
                RequestNumber = requestNumber,
                RequestTitle = dto.RequestTitle,
                RequestDescription = dto.RequestDescription,
                RequestedByPersonUserID = requestedByPersonUserID,
                DepartmentID = dto.DepartmentID,
                DivisionID = dto.DivisionID,
                CategoryID = dto.CategoryID,
                PriorityID = dto.PriorityID,
                StatusID = pendingStatus.StatusID,
                AssignedToPersonUserID = dto.AssignedToPersonUserID,
                DateCreated = DateTime.Now,
                Remarks = dto.Remarks
            };

            _dbContext.JobRequest.Add(jobRequest);
            await _dbContext.SaveChangesAsync();

            // Create status history
            await CreateStatusHistory(jobRequest.JobRequestID, null, pendingStatus.StatusID, requestedByPersonUserID, "Job request created");

            // Send notification to admins
            await _notificationService.NotifyJobRequestSubmitted(jobRequest.JobRequestID, requestedByPersonUserID);

            return await GetJobRequestById(jobRequest.JobRequestID);
        }

        // Update job request
        public async Task<ServiceResponse<JobRequestVM>> UpdateJobRequest(int jobRequestID, UpdateJobRequestDTO dto)
        {
            var jobRequest = await _dbContext.JobRequest.FindAsync(jobRequestID);
            
            if (jobRequest == null)
                throw new NotFoundException(new ErrorResponse("Job request not found"));

            if (!string.IsNullOrEmpty(dto.RequestTitle))
                jobRequest.RequestTitle = dto.RequestTitle;
            
            if (!string.IsNullOrEmpty(dto.RequestDescription))
                jobRequest.RequestDescription = dto.RequestDescription;
            
            if (dto.PriorityID.HasValue)
                jobRequest.PriorityID = dto.PriorityID.Value;
            
            if (!string.IsNullOrEmpty(dto.Remarks))
                jobRequest.Remarks = dto.Remarks;

            jobRequest.DateUpdated = DateTime.Now;

            _dbContext.Entry(jobRequest).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            return await GetJobRequestById(jobRequestID);
        }

        // Assign job request to IT staff
        public async Task<ServiceResponse<JobRequestVM>> AssignJobRequest(int jobRequestID, AssignJobRequestDTO dto)
        {
            var jobRequest = await _dbContext.JobRequest.FindAsync(jobRequestID);
            
            if (jobRequest == null)
                throw new NotFoundException(new ErrorResponse("Job request not found"));

            // Get assigned status
            var assignedStatus = await _dbContext.JobRequestStatus
                .FirstOrDefaultAsync(s => s.StatusCode == "ASSIGNED");
            
            if (assignedStatus == null)
                throw new NotFoundException(new ErrorResponse("Assigned status not found"));

            var previousStatusID = jobRequest.StatusID;
            
            jobRequest.AssignedToPersonUserID = dto.AssignedToPersonUserID;
            jobRequest.DateAssigned = DateTime.Now;
            jobRequest.StatusID = assignedStatus.StatusID;
            jobRequest.DateUpdated = DateTime.Now;

            if (!string.IsNullOrEmpty(dto.Remarks))
                jobRequest.Remarks = dto.Remarks;

            _dbContext.Entry(jobRequest).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            // Create status history
            await CreateStatusHistory(jobRequestID, previousStatusID, assignedStatus.StatusID, dto.AssignedToPersonUserID, $"Assigned to staff. {dto.Remarks}");

            return await GetJobRequestById(jobRequestID);
        }

        // Update job request status
        public async Task<ServiceResponse<JobRequestVM>> UpdateJobRequestStatus(int jobRequestID, UpdateJobRequestStatusDTO dto, int changedByPersonUserID)
        {
            var jobRequest = await _dbContext.JobRequest.FindAsync(jobRequestID);
            
            if (jobRequest == null)
                throw new NotFoundException(new ErrorResponse("Job request not found"));

            var previousStatusID = jobRequest.StatusID;
            
            jobRequest.StatusID = dto.StatusID;
            jobRequest.DateUpdated = DateTime.Now;

            if (!string.IsNullOrEmpty(dto.ActionTaken))
                jobRequest.ActionTaken = dto.ActionTaken;

            // Check if status is "In Progress" and set DateStarted
            var newStatus = await _dbContext.JobRequestStatus.FindAsync(dto.StatusID);
            if (newStatus?.StatusCode == "IN_PROGRESS" && !jobRequest.DateStarted.HasValue)
                jobRequest.DateStarted = DateTime.Now;

            // Check if status is "Completed" and set DateCompleted
            if (newStatus?.StatusCode == "COMPLETED" && !jobRequest.DateCompleted.HasValue)
                jobRequest.DateCompleted = DateTime.Now;

            _dbContext.Entry(jobRequest).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            // Create status history
            await CreateStatusHistory(jobRequestID, previousStatusID, dto.StatusID, changedByPersonUserID, dto.Comments);

            return await GetJobRequestById(jobRequestID);
        }

        // Delete job request
        public async Task<ServiceResponse<bool>> DeleteJobRequest(int jobRequestID)
        {
            var jobRequest = await _dbContext.JobRequest.FindAsync(jobRequestID);
            
            if (jobRequest == null)
                throw new NotFoundException(new ErrorResponse("Job request not found"));

            _dbContext.JobRequest.Remove(jobRequest);
            await _dbContext.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Success = true,
                Status = 200,
                Data = true,
                Message = "Job request deleted successfully"
            };
        }

        // Upload attachment
        public async Task<ServiceResponse<string>> UploadAttachment(int jobRequestID, IFormFile file)
        {
            var jobRequest = await _dbContext.JobRequest.FindAsync(jobRequestID);
            
            if (jobRequest == null)
                throw new NotFoundException(new ErrorResponse("Job request not found"));

            if (file == null || file.Length == 0)
                throw new BadRequestException(new ErrorResponse("No file provided"));

            // Validate file size (max 5MB)
            if (file.Length > 5 * 1024 * 1024)
                throw new BadRequestException(new ErrorResponse("File size exceeds 5MB limit"));

            // Validate file type (images only)
            var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif" };
            if (!allowedTypes.Contains(file.ContentType.ToLower()))
                throw new BadRequestException(new ErrorResponse("Only image files (JPEG, PNG, GIF) are allowed"));

            // Convert to base64
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            var fileBytes = memoryStream.ToArray();
            var base64String = Convert.ToBase64String(fileBytes);
            var dataUrl = $"data:{file.ContentType};base64,{base64String}";

            // Store in PhotoProof column
            jobRequest.PhotoProof = dataUrl;
            jobRequest.DateUpdated = DateTime.Now;

            _dbContext.Entry(jobRequest).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            return new ServiceResponse<string>
            {
                Success = true,
                Status = 200,
                Data = dataUrl,
                Message = "Attachment uploaded successfully"
            };
        }

        // Get pending approvals
        public async Task<ServiceResponse<List<JobRequestVM>>> GetPendingApprovals()
        {
            var pendingStatus = await _dbContext.JobRequestStatus
                .FirstOrDefaultAsync(s => s.StatusCode == "PENDING_APPROVAL");
            
            if (pendingStatus == null)
                return new ServiceResponse<List<JobRequestVM>>
                {
                    Success = true,
                    Status = 200,
                    Data = new List<JobRequestVM>()
                };

            var jobRequests = await _dbContext.JobRequest
                .Include(jr => jr.RequestedByPersonUser).ThenInclude(pu => pu!.Person)
                .Include(jr => jr.AssignedToPersonUser).ThenInclude(pu => pu!.Person)
                .Include(jr => jr.Department)
                .Include(jr => jr.Division)
                .Include(jr => jr.Category)
                .Include(jr => jr.Priority)
                .Include(jr => jr.Status)
                .Where(jr => jr.StatusID == pendingStatus.StatusID)
                .OrderByDescending(jr => jr.DateCreated)
                .ToListAsync();

            var jobRequestVMs = jobRequests.Select(jr => MapToViewModel(jr)).ToList();

            return new ServiceResponse<List<JobRequestVM>>
            {
                Success = true,
                Status = 200,
                Data = jobRequestVMs
            };
        }

        // Approve job request
        public async Task<ServiceResponse<JobRequestVM>> ApproveJobRequest(int jobRequestID, ApproveRejectJobRequestDTO dto, int approvedByPersonUserID)
        {
            var jobRequest = await _dbContext.JobRequest.FindAsync(jobRequestID);
            
            if (jobRequest == null)
                throw new NotFoundException(new ErrorResponse("Job request not found"));

            // Get approved status
            var approvedStatus = await _dbContext.JobRequestStatus
                .FirstOrDefaultAsync(s => s.StatusCode == "APPROVED");
            
            if (approvedStatus == null)
                throw new NotFoundException(new ErrorResponse("Approved status not found"));

            var previousStatusID = jobRequest.StatusID;
            
            jobRequest.StatusID = approvedStatus.StatusID;
            jobRequest.DateUpdated = DateTime.Now;

            _dbContext.Entry(jobRequest).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            // Create approval history
            var approvalHistory = new JobRequestApprovalHistory
            {
                JobRequestID = jobRequestID,
                ApprovedByPersonUserID = approvedByPersonUserID,
                ApprovalStatus = "approved",
                Comments = dto.Comments,
                ApprovedAt = DateTime.Now
            };
            
            _dbContext.JobRequestApprovalHistory.Add(approvalHistory);
            await _dbContext.SaveChangesAsync();

            // Create status history
            await CreateStatusHistory(jobRequestID, previousStatusID, approvedStatus.StatusID, approvedByPersonUserID, $"Approved. {dto.Comments}");

            // Send notification to requester
            await _notificationService.NotifyJobRequestApproved(jobRequestID, approvedByPersonUserID);

            return await GetJobRequestById(jobRequestID);
        }

        // Reject job request
        public async Task<ServiceResponse<JobRequestVM>> RejectJobRequest(int jobRequestID, ApproveRejectJobRequestDTO dto, int rejectedByPersonUserID)
        {
            var jobRequest = await _dbContext.JobRequest.FindAsync(jobRequestID);
            
            if (jobRequest == null)
                throw new NotFoundException(new ErrorResponse("Job request not found"));

            // Get rejected status
            var rejectedStatus = await _dbContext.JobRequestStatus
                .FirstOrDefaultAsync(s => s.StatusCode == "REJECTED");
            
            if (rejectedStatus == null)
                throw new NotFoundException(new ErrorResponse("Rejected status not found"));

            var previousStatusID = jobRequest.StatusID;
            
            jobRequest.StatusID = rejectedStatus.StatusID;
            jobRequest.DateUpdated = DateTime.Now;

            _dbContext.Entry(jobRequest).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            // Create approval history
            var approvalHistory = new JobRequestApprovalHistory
            {
                JobRequestID = jobRequestID,
                ApprovedByPersonUserID = rejectedByPersonUserID,
                ApprovalStatus = "rejected",
                Comments = dto.Comments,
                ApprovedAt = DateTime.Now
            };
            
            _dbContext.JobRequestApprovalHistory.Add(approvalHistory);
            await _dbContext.SaveChangesAsync();

            // Create status history
            await CreateStatusHistory(jobRequestID, previousStatusID, rejectedStatus.StatusID, rejectedByPersonUserID, $"Rejected. {dto.Comments}");

            // Send notification to requester
            await _notificationService.NotifyJobRequestRejected(jobRequestID, rejectedByPersonUserID, dto.Comments ?? "No reason provided");

            return await GetJobRequestById(jobRequestID);
        }

        // Get categories
        public async Task<ServiceResponse<List<JobRequestCategory>>> GetCategories()
        {
            var categories = await _dbContext.JobRequestCategory
                .Where(c => c.IsActive == true)
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            return new ServiceResponse<List<JobRequestCategory>>
            {
                Success = true,
                Status = 200,
                Data = categories
            };
        }

        // Get priorities
        public async Task<ServiceResponse<List<JobRequestPriority>>> GetPriorities()
        {
            var priorities = await _dbContext.JobRequestPriority
                .Where(p => p.IsActive == true)
                .OrderBy(p => p.PriorityLevel)
                .ToListAsync();

            return new ServiceResponse<List<JobRequestPriority>>
            {
                Success = true,
                Status = 200,
                Data = priorities
            };
        }

        // Get statuses
        public async Task<ServiceResponse<List<JobRequestStatus>>> GetStatuses()
        {
            var statuses = await _dbContext.JobRequestStatus
                .Where(s => s.IsActive == true)
                .OrderBy(s => s.SortOrder)
                .ToListAsync();

            return new ServiceResponse<List<JobRequestStatus>>
            {
                Success = true,
                Status = 200,
                Data = statuses
            };
        }

        // Get dashboard stats (Admin)
        public async Task<ServiceResponse<DashboardStatsVM>> GetDashboardStats()
        {
            var now = DateTime.Now;
            var firstDayOfMonth = new DateTime(now.Year, now.Month, 1);

            var completedStatus = await _dbContext.JobRequestStatus
                .FirstOrDefaultAsync(s => s.StatusCode == "COMPLETED");
            
            var pendingApprovalStatus = await _dbContext.JobRequestStatus
                .FirstOrDefaultAsync(s => s.StatusCode == "PENDING_APPROVAL");

            var stats = new DashboardStatsVM
            {
                OpenRequests = await _dbContext.JobRequest
                    .CountAsync(jr => jr.Status!.StatusGroup == "active"),
                
                PendingApprovals = pendingApprovalStatus != null 
                    ? await _dbContext.JobRequest.CountAsync(jr => jr.StatusID == pendingApprovalStatus.StatusID)
                    : 0,
                
                CompletedThisMonth = completedStatus != null
                    ? await _dbContext.JobRequest.CountAsync(jr => 
                        jr.StatusID == completedStatus.StatusID && 
                        jr.DateCompleted >= firstDayOfMonth)
                    : 0,
                
                OverdueRequests = await _dbContext.JobRequest
                    .CountAsync(jr => 
                        jr.TargetCompletionDate.HasValue && 
                        jr.TargetCompletionDate < now && 
                        jr.Status!.IsTerminal != true)
            };

            // Calculate average turnaround
            var completedRequests = await _dbContext.JobRequest
                .Where(jr => jr.DateCompleted.HasValue)
                .Select(jr => new { jr.DateCreated, jr.DateCompleted })
                .ToListAsync();

            if (completedRequests.Any())
            {
                var totalDays = completedRequests
                    .Sum(jr => (jr.DateCompleted!.Value - jr.DateCreated).TotalDays);
                stats.AvgTurnaroundDays = (decimal)(totalDays / completedRequests.Count);
            }

            // By Status
            stats.ByStatus = await _dbContext.JobRequest
                .GroupBy(jr => jr.Status!.StatusName)
                .Select(g => new StatusCountVM
                {
                    Status = g.Key ?? "Unknown",
                    Count = g.Count()
                })
                .ToListAsync();

            // By Priority
            stats.ByPriority = await _dbContext.JobRequest
                .GroupBy(jr => jr.Priority!.PriorityName)
                .Select(g => new PriorityCountVM
                {
                    Priority = g.Key ?? "Unknown",
                    Count = g.Count()
                })
                .ToListAsync();

            return new ServiceResponse<DashboardStatsVM>
            {
                Success = true,
                Status = 200,
                Data = stats
            };
        }

        // Get user dashboard stats
        public async Task<ServiceResponse<UserDashboardStatsVM>> GetUserDashboardStats(int personUserID)
        {
            var completedStatus = await _dbContext.JobRequestStatus
                .FirstOrDefaultAsync(s => s.StatusCode == "COMPLETED");

            var stats = new UserDashboardStatsVM
            {
                TotalRequests = await _dbContext.JobRequest
                    .CountAsync(jr => jr.RequestedByPersonUserID == personUserID),
                
                PendingRequests = await _dbContext.JobRequest
                    .CountAsync(jr => 
                        jr.RequestedByPersonUserID == personUserID && 
                        jr.Status!.StatusGroup == "pending"),
                
                CompletedRequests = completedStatus != null
                    ? await _dbContext.JobRequest.CountAsync(jr => 
                        jr.RequestedByPersonUserID == personUserID && 
                        jr.StatusID == completedStatus.StatusID)
                    : 0
            };

            return new ServiceResponse<UserDashboardStatsVM>
            {
                Success = true,
                Status = 200,
                Data = stats
            };
        }

        // Helper: Generate request number
        private async Task<string> GenerateRequestNumber()
        {
            var year = DateTime.Now.Year;
            var lastRequest = await _dbContext.JobRequest
                .Where(jr => jr.RequestNumber.StartsWith($"JR-{year}-"))
                .OrderByDescending(jr => jr.RequestNumber)
                .FirstOrDefaultAsync();

            int nextNumber = 1;
            if (lastRequest != null)
            {
                var parts = lastRequest.RequestNumber.Split('-');
                if (parts.Length == 3 && int.TryParse(parts[2], out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            return $"JR-{year}-{nextNumber:D4}";
        }

        // Helper: Create status history
        private async Task CreateStatusHistory(int jobRequestID, int? previousStatusID, int newStatusID, int changedByPersonUserID, string? comments)
        {
            var statusHistory = new JobRequestStatusHistory
            {
                JobRequestID = jobRequestID,
                PreviousStatusID = previousStatusID,
                NewStatusID = newStatusID,
                ChangedByPersonUserID = changedByPersonUserID,
                ChangedAt = DateTime.Now,
                Comments = comments
            };

            _dbContext.JobRequestStatusHistory.Add(statusHistory);
            await _dbContext.SaveChangesAsync();
        }

        // Helper: Map to ViewModel
        private JobRequestVM MapToViewModel(JobRequest jr)
        {
            return new JobRequestVM
            {
                JobRequestID = jr.JobRequestID,
                RequestNumber = jr.RequestNumber,
                RequestTitle = jr.RequestTitle,
                RequestDescription = jr.RequestDescription,
                RequestedBy = jr.RequestedByPersonUserID,
                RequesterName = jr.RequestedByPersonUser?.Person != null 
                    ? $"{jr.RequestedByPersonUser.Person.FirstName} {jr.RequestedByPersonUser.Person.LastName}"
                    : null,
                RequesterEmail = jr.RequestedByPersonUser?.Person?.EmailAddress,
                AssignedTo = jr.AssignedToPersonUserID,
                AssigneeName = jr.AssignedToPersonUser?.Person != null 
                    ? $"{jr.AssignedToPersonUser.Person.FirstName} {jr.AssignedToPersonUser.Person.LastName}"
                    : null,
                DepartmentID = jr.DepartmentID,
                DepartmentName = jr.Department?.DepartmentName,
                DivisionID = jr.DivisionID,
                DivisionName = jr.Division?.DivisionName,
                CategoryID = jr.CategoryID,
                CategoryName = jr.Category?.CategoryName,
                PriorityID = jr.PriorityID,
                PriorityName = jr.Priority?.PriorityName,
                PriorityColor = jr.Priority?.Color,
                StatusID = jr.StatusID,
                StatusName = jr.Status?.StatusName,
                StatusCode = jr.Status?.StatusCode,
                StatusColor = jr.Status?.Color,
                DateCreated = jr.DateCreated,
                DateUpdated = jr.DateUpdated,
                DateAssigned = jr.DateAssigned,
                DateStarted = jr.DateStarted,
                DateCompleted = jr.DateCompleted,
                TargetCompletionDate = jr.TargetCompletionDate,
                Remarks = jr.Remarks,
                ActionTaken = jr.ActionTaken,
                PhotoProof = jr.PhotoProof
            };
        }
    }
}
