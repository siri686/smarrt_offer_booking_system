namespace OfferBookingAPI.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string BookingReference { get; set; } = string.Empty;

        public int OfferId { get; set; }

        public int SlotId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerPhone { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        public int PeopleCount { get; set; }

        public string SpecialNote { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}