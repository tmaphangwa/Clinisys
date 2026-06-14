namespace Clinisys.Models
{
    public class Illness
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string ClinicId { get; set; }

        public ICollection<Diagnosis>? Diagnosises { get; set; }
        public ICollection<IllnessMedicine>? IllnesMedicine { get; set; }
        public Clinic? Clinic { get; set; }
    }
}