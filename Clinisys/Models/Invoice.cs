using System.ComponentModel.DataAnnotations.Schema;

namespace Clinisys.Models
{
    public class Invoice
    {
        public required string Id { get; set; }
        public required double Amount {  get; set; }
        public double? PayedAmount { get; set; }
        public required string Description { get; set; }
        public string? PatientId { get; set; }
        public string? ClinicId { get; set; }

        [ForeignKey(nameof(PatientId))]
        public required Patient Patient { get; set; }
        public required Clinic Clinic { get; set; }
    }
}
