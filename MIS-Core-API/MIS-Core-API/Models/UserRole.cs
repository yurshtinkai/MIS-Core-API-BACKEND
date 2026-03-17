using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    public class UserRole
    {
        [Key]
        public int UserRoleID { get; set; }
        public int UserID { get; set; }
        public int RoleID { get; set; }
        
        [ForeignKey("UserID")]
        public virtual User? User { get; set; }
        
        [ForeignKey("RoleID")]
        public virtual Role? Role { get; set; }
    }
}