using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models.DataTransferObjects
{
    public class CreatePersonUserDTO
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public string? MiddleName { get; set; }

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        public string CellphoneNo { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public int RoleID { get; set; }
        public int? DepartmentID { get; set; }
    }
}
