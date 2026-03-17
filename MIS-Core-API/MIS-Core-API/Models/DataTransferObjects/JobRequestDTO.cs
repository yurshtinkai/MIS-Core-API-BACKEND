namespace MIS_Core_API.Models.DataTransferObjects
{
    public class CreateJobRequestDTO
    {
        public required string RequestTitle { get; set; }
        public required string RequestDescription { get; set; }
        public int DepartmentID { get; set; }
        public int? DivisionID { get; set; }
        public int CategoryID { get; set; }
        public int PriorityID { get; set; }
        public int? AssignedToPersonUserID { get; set; }
        public string? Remarks { get; set; }
    }

    public class UpdateJobRequestDTO
    {
        public string? RequestTitle { get; set; }
        public string? RequestDescription { get; set; }
        public int? PriorityID { get; set; }
        public string? Remarks { get; set; }
    }

    public class AssignJobRequestDTO
    {
        public int AssignedToPersonUserID { get; set; }
        public string? Remarks { get; set; }
    }

    public class UpdateJobRequestStatusDTO
    {
        public int StatusID { get; set; }
        public string? Comments { get; set; }
        public string? ActionTaken { get; set; }
    }

    public class ApproveRejectJobRequestDTO
    {
        public string? Comments { get; set; }
    }
}
