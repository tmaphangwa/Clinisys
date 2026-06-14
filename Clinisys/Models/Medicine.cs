namespace Clinisys.Models
{
    public class Medicine
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required string ClinicId { get; set; }

        public Clinic? Clinic { get; set; }
        public ICollection<IllnessMedicine>? IllnessMedicine { get; set;}
    }
}
