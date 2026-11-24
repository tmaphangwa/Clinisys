namespace Clinisys.Models
{
    public class ClinicSuscription
    {
        public required string Id { get; set; }
        public required string ClinicId { get; set; }
        public required string SuscriptionId { get; set; }
        public required DateTime SuscriptionDate { get; set; }
        public required DateTime ExpireDate { get; set; }

        public Clinic? Clinic { get; set; }
        public Subscription? Subscription { get; set; }
    }
}
