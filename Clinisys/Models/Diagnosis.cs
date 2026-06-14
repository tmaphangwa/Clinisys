namespace Clinisys.Models
{
    public class Diagnosis
    {
        public required string Id { get; set; }
        public string? Description { get; set; }
        public required DateOnly DateDiagnosed { get; set; }
        public string? IllnessId { get; set; }
        public required string PatientId { get; set; }
        public required string ClinicId { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
        public Clinic? Clinic { get; set; }
        public Illness? Illness { get; set; }
        public Patient? Patient { get; set; }
    }
}
