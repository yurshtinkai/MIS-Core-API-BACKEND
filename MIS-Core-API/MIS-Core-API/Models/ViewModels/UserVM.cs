namespace MIS_Core_API.Models.ViewModels
{
    public class UserVM
    {
        public int UserID { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedByUserID { get; set; }
        public string? CreatedByUserName { get; set; }
        public DateTime? LastLogin { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedByUserID { get; set; }
        public string? UpdatedByUserName { get; set; }
        public bool? IsActive { get; set; }
    }
}