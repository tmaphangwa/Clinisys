namespace Clinisys.Models
{
    public class Booking
    {
        required public string Id { get; set; }
        public string? Name { get; set; }
        public DateTime AppoitmentDate { get; set; }
        public DateOnly DateCreated { get; set; }
        public string? BookingTypeId { get; set; }
        public string? Address { get; set; }
        public string? UserId { get; set; }

        public BookingType? BookingType { get; set; }
    }
}
