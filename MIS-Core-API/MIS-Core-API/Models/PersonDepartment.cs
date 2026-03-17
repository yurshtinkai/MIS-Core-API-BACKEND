using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    public class PersonDepartment
    {
        [Key]
        public int PersonDepartmentID { get; set; }
        public int PersonID { get; set; }
        public int DepartmentID { get; set; }

        [ForeignKey("PersonID")]
        public virtual Person? Person { get; set; }

        [ForeignKey("DepartmentID")]
        public virtual Department? Department { get; set; }
    }
}
