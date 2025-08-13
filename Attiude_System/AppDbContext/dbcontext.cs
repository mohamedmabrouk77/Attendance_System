using Attendance_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Attendance_System.AppDbContext
{
    public class dbcontext : DbContext
    {
        public dbcontext(DbContextOptions options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Employee)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.EmployeeId);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer("myconnection")
                .EnableSensitiveDataLogging(); // تفعيل تسجيل البيانات الحساسة
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
    }
}
