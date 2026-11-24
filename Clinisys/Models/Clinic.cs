namespace Clinisys.Models
{
    public class Clinic
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required DateOnly DateCreated { get; set; }
        public DateOnly? DatePayed { get; set; }
        public required string SubscriptionId { get; set; }

        public ICollection<Appointment>? Apointment { get; set; }
        public ICollection<ClinicSuscription>? ClinicSuscriptions { get; set; }
        public ICollection<Diagnosis>? Diagnosis { get; set; }
        public ICollection<Employee>? Employee { get; set; }
        public ICollection<Illness>? Illness { get; set; }
        public ICollection<Invoice>? Invoice { get; set; }
        public ICollection<Medicine>? Medicines { get; set; }
        public ICollection<Patient>? Patient { get; set; }
        public Subscription? Subscription { get; set; }
    }
}
