namespace Clinisys.Models
{
    public class Subscription
    {
        public required string Id { get; set; }
        public required string Type { get; set; }

        public ICollection<Clinic>? Clinics { get; set; }
        public ICollection<ClinicSuscription>? Suscriptions { get; set; }
    }
}
