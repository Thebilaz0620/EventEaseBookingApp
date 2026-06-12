using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEaseBookingApp.Models
{
    public class Bookings
    {
        [Key]
        public int BookingId { get; set; }

        public DateTime BookingDate { get; set; }

        public int EventId { get; set; }

        [ForeignKey("EventId")]
        public Events? Event { get; set; }
    }
}
