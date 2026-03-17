namespace MIS_Core_API.Models.ViewModels
{
    public class LoginUserVM
    {
        public PersonUser? PersonUser { get; set; }
        public UserRole? UserRole { get; set; }
        public required string Token { get; set; }
        public required int ExpireDays { get; set; }
    }
}