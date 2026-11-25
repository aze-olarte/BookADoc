using BookADoc.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace BookADoc.Api.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<User> Users => Set<User>();
  public DbSet<Specialization> Specializations => Set<Specialization>();
  public DbSet<DoctorProfile> DoctorProfiles => Set<DoctorProfile>();
  public DbSet<PatientProfile> PatientProfiles => Set<PatientProfile>();
  public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();
  public DbSet<Appointment> Appointments => Set<Appointment>();
  public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

  private const string DemoPasswordHash = "$2a$11$fQKMP0qaapqitT1LgvkUUeH82eakGm4hiE2fuop5nagjgPfF98sjq";

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);

    // ---------- Token ----------
    modelBuilder.Entity<RefreshToken>(e =>
    {
      e.HasIndex(t => t.TokenHash).IsUnique();
      e.HasOne(t => t.User)
        .WithMany()
        .HasForeignKey(t => t.UserId)
        .OnDelete(DeleteBehavior.Cascade);
    });

    // ---------- User ----------
    modelBuilder.Entity<User>(e =>
    {
      e.Property(u => u.Name).HasMaxLength(100).IsRequired();
      e.Property(u => u.Email).HasMaxLength(254).IsRequired();
      e.HasIndex(u => u.Email).IsUnique();
      e.Property(u => u.Role).HasConversion<string>().HasMaxLength(20);

      e.HasOne(u => u.DoctorProfile)
       .WithOne(d => d.User)
       .HasForeignKey<DoctorProfile>(d => d.UserId)
       .OnDelete(DeleteBehavior.Restrict);

      e.HasOne(u => u.PatientProfile)
       .WithOne(p => p.User)
       .HasForeignKey<PatientProfile>(p => p.UserId)
       .OnDelete(DeleteBehavior.Restrict);
    });

    // ---------- Specialization ----------
    modelBuilder.Entity<Specialization>(e =>
    {
      e.Property(s => s.Name).HasMaxLength(100).IsRequired();
      e.HasIndex(s => s.Name).IsUnique();
    });

    // ---------- DoctorProfile ----------
    modelBuilder.Entity<DoctorProfile>(e =>
    {
      e.Property(d => d.LicenseNumber).HasMaxLength(50).IsRequired();
      e.HasIndex(d => d.LicenseNumber).IsUnique();
      e.Property(d => d.Bio).HasMaxLength(1000);
      e.Property(d => d.ConsultationFee).HasPrecision(10, 2);

      e.HasOne(d => d.Specialization)
       .WithMany()
       .HasForeignKey(d => d.SpecializationId)
       .OnDelete(DeleteBehavior.Restrict);   
    });

    // ---------- AvailabilitySlot ----------
    modelBuilder.Entity<AvailabilitySlot>(e =>
    {
      e.HasOne(s => s.DoctorProfile)
       .WithMany(d => d.AvailabilitySlots)
       .HasForeignKey(s => s.DoctorProfileId)
       .OnDelete(DeleteBehavior.Restrict);

      e.HasIndex(s => new { s.DoctorProfileId, s.Date, s.StartTime }).IsUnique();
    });

    // ---------- Appointment ----------
    modelBuilder.Entity<Appointment>(e =>
    {
      e.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
      e.Property(a => a.Reason).HasMaxLength(500);
      e.Property(a => a.Notes).HasMaxLength(2000);

      e.HasOne(a => a.PatientProfile)
       .WithMany(p => p.Appointments)
       .HasForeignKey(a => a.PatientProfileId)
       .OnDelete(DeleteBehavior.Restrict);

      e.HasOne(a => a.AvailabilitySlot)
       .WithMany(s => s.Appointments)
       .HasForeignKey(a => a.AvailabilitySlotId)
       .OnDelete(DeleteBehavior.Restrict);

      e.HasIndex(a => a.AvailabilitySlotId)
       .IsUnique()
       .HasDatabaseName("IX_Appointments_ActiveSlot")
       .HasFilter($"\"Status\" <> '{nameof(AppointmentStatus.Cancelled)}'");

      e.HasIndex(a => a.PatientProfileId);
    });

    // ---------- Data Seeding ----------
    // All demo accounts use the password: P@ssw0rd
    modelBuilder.Entity<Specialization>().HasData(
      new Specialization { Id = 1, Name = "General Practice" },
      new Specialization { Id = 2, Name = "Hematology" },
      new Specialization { Id = 3, Name = "Pediatrics" }
    );

    modelBuilder.Entity<User>().HasData(
      new User
      {
        Id = 1, Name = "Admin", Email = "admin@bookadoc.com",
        PasswordHash = DemoPasswordHash, Role = Role.Admin,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      },
      new User
      {
        Id = 2, Name = "Doctor 1", Email = "doctor1@bookadoc.com",
        PasswordHash = DemoPasswordHash, Role = Role.Doctor,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      },
      new User
      {
        Id = 3, Name = "Doctor 2", Email = "doctor2@bookadoc.com",
        PasswordHash = DemoPasswordHash, Role = Role.Doctor,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      },
      new User
      {
        Id = 4, Name = "Patient 1", Email = "patient1@bookadoc.com",
        PasswordHash = DemoPasswordHash, Role = Role.Patient,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      },
      new User
      {
        Id = 5, Name = "Patient 2", Email = "patient2@bookadoc.com",
        PasswordHash = DemoPasswordHash, Role = Role.Patient,
        CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
      }
    );

    modelBuilder.Entity<DoctorProfile>().HasData(
      new DoctorProfile { Id = 1, LicenseNumber = "1234A", ConsultationFee = 5.00M, UserId = 2, SpecializationId = 1 },
      new DoctorProfile { Id = 2, LicenseNumber = "1234B", ConsultationFee = 7.00M, UserId = 3, SpecializationId = 2 }
    );

    // Every Patient user needs a profile
    modelBuilder.Entity<PatientProfile>().HasData(
      new PatientProfile { Id = 1, UserId = 4 },
      new PatientProfile { Id = 2, UserId = 5 }
    );

    modelBuilder.Entity<AvailabilitySlot>().HasData(
      new AvailabilitySlot { Id = 1, DoctorProfileId = 1, Date = new DateOnly(2027, 1, 4), StartTime = new TimeOnly(9, 0, 0),  EndTime = new TimeOnly(10, 0, 0) },
      new AvailabilitySlot { Id = 2, DoctorProfileId = 1, Date = new DateOnly(2027, 1, 4), StartTime = new TimeOnly(11, 0, 0), EndTime = new TimeOnly(12, 0, 0) },
      new AvailabilitySlot { Id = 3, DoctorProfileId = 2, Date = new DateOnly(2027, 1, 4), StartTime = new TimeOnly(13, 0, 0), EndTime = new TimeOnly(14, 0, 0) }
    );
  }
}