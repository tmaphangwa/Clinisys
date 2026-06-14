using System.ComponentModel.DataAnnotations.Schema;

namespace Clinisys.Models
{
    public class Contact
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public required string Id { get; set; }
        public string? Stand {  get; set; }
        public string? Street { get; set; }
        public string? Suburb { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? Country { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Cell { get; set; }
        public string? Province { get; set; }
        public string? PatientId { get; set; }
        public string? EmployeeId { get; set; }

        public Patient? Patient { get; set; }
        public Employee? Employee { get; set; }
    }
}
