using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEaseBookingApp.Models
{
    public class Events
    {
        [Key]
        public int EventId { get; set; }

        [Required]
        public string EventName { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        // Foreign Key
        public int VenueId { get; set; }

        [ForeignKey("VenueId")]
        public Venues? Venue { get; set; }

        public int? EventTypeId { get; set; }

        public EventType? EventType { get; set; }
    }
}
