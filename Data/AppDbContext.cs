using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace BookADoc.Api.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<User> Users => Set<User>();
  public DbSet<Specialization> Specializations => Set<Specialization>();
  public DbSet<DoctorProfile> DoctorProfiles => Set<DoctorProfile>();
  public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();
  public DbSet<Appointment> Appointments => Set<Appointment>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder); // call this to apply the configurations

    modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

    modelBuilder.Entity<DoctorProfile>().Property(d => d.ConsultationFee).HasPrecision(10, 2);

    modelBuilder.Entity<User>().HasOne(u => u.DoctorProfile).WithOne(d => d.User).HasForeignKey<DoctorProfile>(d => d.UserId);

    modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();

    modelBuilder.Entity<Appointment>().Property(a => a.Status).HasConversion<string>();

    modelBuilder.Entity<AvailabilitySlot>().HasIndex(a => new { a.DoctorProfileId, a.StartTime, a.Date }).IsUnique();

    // Data Seeding

    modelBuilder.Entity<Specialization>().HasData(
      new Specialization { Id = 1, Name = "General Practice" },
      new Specialization { Id = 2, Name = "Hematology" },
      new Specialization { Id = 3, Name = "Pediatrics" }
    );

    modelBuilder.Entity<User>().HasData(
      new User
      {
        Id = 1,
        Name = "Admin",
        Email = "admin@bookadoc.com",
        PasswordHash = "$2a$11$PdawigX/gX/rWPnFwPFmiOIL0ul/o4QSgF2/hmzBrQDLiJ0Y0/ize",
        Role = Role.Admin,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      },
      new User
      {
        Id = 2,
        Name = "Doctor 1",
        Email = "doctor1@bookadoc.com",
        PasswordHash = "$2a$11$xE01a.2D6VsjMOzqKMN9AOatHEd55xej750hAKD8gZJqsIUaL8ceK",
        Role = Role.Doctor,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      },
      new User
      {
        Id = 3,
        Name = "Doctor 2",
        Email = "doctor2@bookadoc.com",
        PasswordHash = "$2a$11$3HJjhcFXX8jYnI8CDR0oMeGp7rGEpw.jM.woRilGY.Qhct6o4jU9.",
        Role = Role.Doctor,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      },
      new User
      {
        Id = 4,
        Name = "Patient 1",
        Email = "patient1@bookadoc.com",
        PasswordHash = "$2a$11$8wRoIYdqewj1LrPh1bokPuGDcQ2wDHOkIIvcIRD1QmPFPIalnOoga",
        Role = Role.Patient,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      },
      new User
      {
        Id = 5,
        Name = "Patient 2",
        Email = "patient2@bookadoc.com",
        PasswordHash = "$2a$11$IOm22jg767rLguMxF.1OwOuehNkiupMdS/zZy6xw97TZd7TWq9QgS",
        Role = Role.Patient,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      }
    );

    modelBuilder.Entity<DoctorProfile>().HasData(
      new DoctorProfile
      {
        Id = 1,
        LicenseNumber = "1234A",
        ConsultationFee = 5.00M,
        UserId = 2,
        SpecializationId = 1
      },
      new DoctorProfile
      {
        Id = 2,
        LicenseNumber = "1234B",
        ConsultationFee = 7.00M,
        UserId = 3,
        SpecializationId = 2
      }
    );

    modelBuilder.Entity<AvailabilitySlot>().HasData(
      new AvailabilitySlot
      {
        Id = 1,
        Date = new DateOnly(2026, 4, 1),
        StartTime = new TimeOnly(9, 0, 0),
        EndTime = new TimeOnly(10, 0, 0),
        IsBooked = false,
        DoctorProfileId = 1
      },
      new AvailabilitySlot
      {
        Id = 2,
        Date = new DateOnly(2026, 4, 1),
        StartTime = new TimeOnly(11, 0, 0),
        EndTime = new TimeOnly(12, 0, 0),
        IsBooked = false,
        DoctorProfileId = 1
      },
      new AvailabilitySlot
      {
        Id = 3,
        Date = new DateOnly(2026, 4, 1),
        StartTime = new TimeOnly(13, 0, 0),
        EndTime = new TimeOnly(14, 0, 0),
        IsBooked = false,
        DoctorProfileId = 2
      }
    );
  }
}