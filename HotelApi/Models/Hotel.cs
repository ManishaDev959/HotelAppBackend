using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HotelApi.Models
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required]
        public string HotelName { get; set; } = null!;

        public string? Address { get; set; }

        // stored path like "/images/abc.jpg"
        public string? ImageUrl { get; set; }

        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
}
