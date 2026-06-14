using System.ComponentModel;

namespace Clinisys.Models
{
    public enum Sex
    {
        Male, Female
    }
    public class Patient
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Surname { get; set; }
        public required string IdNumber { get; set; }
        public required string Gender { get; set; }
        public string? Address { get; set; }
        public required DateOnly DateOfBirth { get; set; }
        [DefaultValue(0.0)]
        public double? Balance { get; set; }
        public string? ClinicId { get; set; }

        public ICollection<Appointment>? Apointments { get; }
        public Clinic? Clinic { get; set; }
        public Contact? Contact { get; set; }
        public ICollection<Diagnosis>? Diagnosises { get; }
        public ICollection<Invoice>? Invoices { get; }
        public ICollection<PatientAttendence>? PatientAttendence { get; }
    }
}
