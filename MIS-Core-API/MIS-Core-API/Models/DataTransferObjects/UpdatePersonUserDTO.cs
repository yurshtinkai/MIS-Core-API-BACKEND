using System.ComponentModel.DataAnnotations;

namespace MIS_Core_API.Models.DataTransferObjects
{
    public class UpdatePersonUserDTO
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string EmailAddress { get; set; } = string.Empty;

        public string CellphoneNo { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
