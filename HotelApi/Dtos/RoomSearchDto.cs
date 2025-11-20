using System;
using System.ComponentModel.DataAnnotations;

namespace HotelApi.Models
{
    public class RoomSearchDto
    {
        [Required]
        public DateTime FromDate { get; set; }

        [Required]
        public DateTime ToDate { get; set; }

        public int Adults { get; set; } = 2;  // for UI only
        public int Children { get; set; } = 1; // for UI only
    }
}
