using Microsoft.AspNetCore.Identity;

namespace Clinisys.Models
{
    public class Employee
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string Surname { get; set; }
        public DateOnly? DOH { get; set; }
        public string? OccupationId { get; set; }
        public required string UserId { get; set; } 
        public required string ClinicId { get; set; }

        public ICollection<Appointment>? Apointment { get; set; } = null;
        public Clinic? Clinic { get; set; }
        public Contact? Contact { get; set; }
        public Occupation? Occupation { get; set; }
        public ICollection<PatientAttendence>? PatientAttendence { get; set; } = null;
        public IdentityUser? User { get; set; }
    }
}
