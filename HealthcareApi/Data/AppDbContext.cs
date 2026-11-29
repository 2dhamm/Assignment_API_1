using Microsoft.EntityFrameworkCore;
    using HealthcareApi.Models;

    namespace HealthcareApi.Data;

    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Patient> Patients => Set<Patient>();
public DbSet<Doctor> Doctors => Set<Doctor>();
public DbSet<Appointment> Appointments => Set<Appointment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Patient>().ToTable("Patients");
modelBuilder.Entity<Patient>().Property(x => x.Name).HasMaxLength(150).IsRequired();
modelBuilder.Entity<Doctor>().ToTable("Doctors");
modelBuilder.Entity<Doctor>().Property(x => x.Name).HasMaxLength(150).IsRequired();
modelBuilder.Entity<Doctor>().Property(x => x.Specialization).HasMaxLength(150).IsRequired();
modelBuilder.Entity<Appointment>().ToTable("Appointments");
modelBuilder.Entity<Appointment>().HasKey(x => new { x.PatientId, x.DoctorId });
modelBuilder.Entity<Appointment>().HasOne(x => x.Patient).WithMany(x => x.Appointments).HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Cascade);
modelBuilder.Entity<Appointment>().HasOne(x => x.Doctor).WithMany(x => x.Appointments).HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Cascade);
        }
    }
