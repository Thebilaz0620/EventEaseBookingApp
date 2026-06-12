using System.ComponentModel.DataAnnotations;

namespace EventEaseBookingApp.Models
{
    public class EventType
    {
        [Key]
        public int EventTypeId { get; set; }
        [Required]
        public string TypeName { get; set; }

        public ICollection<Events>? Events { get; set; }
    }
}
