using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models
{
    public class Role
    {
        [Key]
        public int RoleID { get; set; }
        public required string RoleName { get; set; }
        public required string RoleCode { get; set; }
        public bool? IsActive { get; set; }
    }
}