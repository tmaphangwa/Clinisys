namespace Clinisys.Models
{
    public class BookingType
    {
        required public string Id { get; set; }
        public string? Name { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}
