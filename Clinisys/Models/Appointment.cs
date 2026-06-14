using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clinisys.Models
{
    public class Appointment: BaseModel
    {
        public required DateOnly DateInitiated { get; set; }
        public required DateTime SetDate { get; set; }
        public required string Frequency { get; set; }
        public string? Description { get; set; }
        [DefaultValue(false)]
        public bool? IsAttended { get; set; } 
        public string? DiagnosisId { get; set; }
        public string? PatientId { get; set; }
        public string? MadeById { get; set; }
        public string? ClinicId { get; set; }

        public Patient? Patient { get; set; }
        public Diagnosis? Diagnosis { get; set; }
        [ForeignKey("MadeById")]
        public Employee? Employee { get; set; }
        public Clinic? Clinic { get; set; }
    }
}
