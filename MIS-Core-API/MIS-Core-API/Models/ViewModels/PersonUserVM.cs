namespace MIS_Core_API.Models.ViewModels
{
    public class PersonUserVM
    {
        public int PersonUserID { get; set; }
        public int PersonID { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string CellphoneNo { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int TasksAssigned { get; set; }
    }
}
