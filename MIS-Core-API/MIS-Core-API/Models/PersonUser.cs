using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MIS_Core_API.Models
{
    public class PersonUser
    {
        [Key]
        public int PersonUserID { get; set; }
        public int PersonID { get; set; }
        public int UserID { get; set; }

        [ForeignKey("PersonID")]
        public virtual Person? Person { get; set; }

        [ForeignKey("UserID")]
        public virtual User? User { get; set; }
    }
}