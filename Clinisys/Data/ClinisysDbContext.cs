using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Clinisys.Data
{
    public class ClinisysDbContext(DbContextOptions<ClinisysDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Clinisys.Models.Subscription> Subscription { get; set; } = default!;
        public DbSet<Clinisys.Models.RefreshToken> RefreshTokens { get; set; } = default!;
        public DbSet<Clinisys.Models.PatientAttendence> PatientAttendence { get; set; } = default!;
        public DbSet<Clinisys.Models.Patient> Patient { get; set; } = default!;
        public DbSet<Clinisys.Models.Occupation> Occupation { get; set; } = default!;
        public DbSet<Clinisys.Models.Notification> Notification { get; set; } = default!;
        public DbSet<Clinisys.Models.Medicine> Medicine { get; set; } = default!;
        public DbSet<Clinisys.Models.Invoice> Invoice { get; set; } = default!;
        public DbSet<Clinisys.Models.IllnessMedicine> IllnessMedicine { get; set; } = default!;
        public DbSet<Clinisys.Models.Illness> Illness { get; set; } = default!;
        public DbSet<Clinisys.Models.Employee> Employee { get; set; } = default!;
        public DbSet<Clinisys.Models.Diagnosis> Diagnosis { get; set; } = default!;
        public DbSet<Clinisys.Models.Contact> Contact { get; set; } = default!;
        public DbSet<Clinisys.Models.ClinicSuscription> ClinicSuscriptions { get; set; } = default!;
        public DbSet<Clinisys.Models.Clinic> Clinic { get; set; } = default!;
        public DbSet<Clinisys.Models.BookingType> BookingType { get; set; } = default!;
        public DbSet<Clinisys.Models.Booking> Booking { get; set; } = default!;
        public DbSet<Clinisys.Models.Appointment> Appointment { get; set; } = default!;
    }
}
