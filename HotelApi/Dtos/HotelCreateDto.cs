using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace HotelApi.Dtos
{
    public class HotelCreateDto
    {
        [Required]
        public string HotelName { get; set; } = null!;

        public string? Address { get; set; }

        public IFormFile? Image { get; set; } // optional image
    }
}
