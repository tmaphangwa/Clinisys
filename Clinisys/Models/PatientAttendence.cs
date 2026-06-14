using System.ComponentModel.DataAnnotations.Schema;

namespace Clinisys.Models
{
    public class PatientAttendence
    {
        public required string Id { get; set; }
        public required DateOnly Date { get; set; }
        public required DateTime NextDate { get; set; }
        public string? Comment { get; set; }
        public string? PatientId { get; set; }
        public string? AttendeeId { get; set; }

        [ForeignKey(nameof(PatientId))]
        public required Patient Patient { get; set; }
        [ForeignKey(nameof(AttendeeId))]
        public required Employee Employee { get; set; }
    }
}
