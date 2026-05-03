using System.Data.Entity;

namespace StudentCRUDApi.Models
{
    public class StudentDBContext : DbContext
    {
        public StudentDBContext() : base("StudentDB")
        {
        }

        public DbSet<Student> Student { get; set; }
    }
}