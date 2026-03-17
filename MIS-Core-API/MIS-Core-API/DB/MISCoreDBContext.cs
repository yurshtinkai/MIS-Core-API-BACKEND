using Microsoft.EntityFrameworkCore;
using MIS_Core_API.Models;

namespace MIS_Core_API.DB
{
    public class MISCoreDBContext : DbContext
    {
        public MISCoreDBContext()
        {
        }
        public MISCoreDBContext(DbContextOptions<MISCoreDBContext> options) : base(options)
        {
        }
        public virtual DbSet<Role> Role { get; set; }
        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<Person> Person { get; set; }
        public virtual DbSet<PersonUser> PersonUser { get; set; }
        public virtual DbSet<PersonDepartment> PersonDepartment { get; set; }
        public virtual DbSet<UserRole> UserRole { get; set; }
        public virtual DbSet<Department> Department { get; set; }
        public virtual DbSet<NationalOffice> NationalOffice { get; set; }
        public virtual DbSet<Division> Division { get; set; }
        public virtual DbSet<Externaloffice> ExternalOffice { get; set; }
        public virtual DbSet<School> School { get; set; }
        
        // Job Request Management System
        public virtual DbSet<JobRequest> JobRequest { get; set; }
        public virtual DbSet<JobRequestCategory> JobRequestCategory { get; set; }
        public virtual DbSet<JobRequestPriority> JobRequestPriority { get; set; }
        public virtual DbSet<JobRequestStatus> JobRequestStatus { get; set; }
        public virtual DbSet<JobRequestAttachment> JobRequestAttachment { get; set; }
        public virtual DbSet<JobRequestStatusHistory> JobRequestStatusHistory { get; set; }
        public virtual DbSet<JobRequestApprovalHistory> JobRequestApprovalHistory { get; set; }
        
        // Notification System
        public virtual DbSet<Notification> Notification { get; set; }
    }
}