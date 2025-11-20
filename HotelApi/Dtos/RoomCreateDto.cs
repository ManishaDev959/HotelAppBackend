using System;
using System.ComponentModel.DataAnnotations;

namespace HotelApi.Models
{
    public class RoomCreateDto
    {
        [Required]
        public int HotelId { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        [Required]
        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; }

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Rent per day must be positive.")]
        public decimal RentPerDay { get; set; }
    }
}
