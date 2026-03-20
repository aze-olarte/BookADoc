using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace BookADoc.Api.Data;
public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options): base(options) {}

  public DbSet<User> Users => Set<User>();
  public DbSet<Specialization> Specializations => Set<Specialization>();
  public DbSet<DoctorProfile> DoctorProfiles => Set<DoctorProfile>();
  public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();
  public DbSet<Appointment> Appointments => Set<Appointment>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder); // call this to apply the configurations

    modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

    modelBuilder.Entity<DoctorProfile>().Property(d=> d.ConsultationFee).HasPrecision(10,2);

    modelBuilder.Entity<User>().HasOne(u => u.DoctorProfile).WithOne(d => d.User).HasForeignKey<DoctorProfile>(d => d.UserId);

    modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();

    modelBuilder.Entity<Appointment>().Property(a => a.Status).HasConversion<string>();

    modelBuilder.Entity<AvailabilitySlot>().HasIndex(a => new {a.DoctorProfileId, a.StartTime, a.Date} ).IsUnique();
  }
}