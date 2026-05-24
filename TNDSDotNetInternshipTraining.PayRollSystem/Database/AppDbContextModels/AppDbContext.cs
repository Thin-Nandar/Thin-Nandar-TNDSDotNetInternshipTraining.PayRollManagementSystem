using Microsoft.EntityFrameworkCore;

namespace TNDSDotNetInternshipTraining.PayRollSystem.Database.AppDbContextModels
{
    public partial class AppDbContext : DbContext
    {
        public AppDbContext()
        {
        }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Attendance> Attendances { get; set; }
        public virtual DbSet<Holiday> Holidays { get; set; }
        public virtual DbSet<AllowancesAndDeduction> AllowancesAndDeductions { get; set; }
        public virtual DbSet<PayrollSlip> PayrollSlips { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                
                optionsBuilder.UseSqlServer("Server=.;Database=PayrollDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Employee>(entity => { entity.HasKey(e => e.EmployeeId); });
            modelBuilder.Entity<Attendance>(entity => { entity.HasKey(e => e.AttendanceId); });
            modelBuilder.Entity<Holiday>(entity => { entity.HasKey(e => e.HolidayId); });
            modelBuilder.Entity<AllowancesAndDeduction>(entity => { entity.HasKey(e => e.AdjustmentId); });
            modelBuilder.Entity<PayrollSlip>(entity => { entity.HasKey(e => e.PayrollId); });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}