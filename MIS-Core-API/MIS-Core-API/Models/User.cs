using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public DateTime? CreatedAt { get; set; }
        public int? CreatedByUserID { get; set; }
        public DateTime? LastLogin { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? UpdatedByUserID { get; set; }      
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}