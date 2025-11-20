using HotelApi.Data;
using HotelApi.Dtos;
using HotelApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public HotelsController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var hotels = await _db.Hotels.ToListAsync();
            return Ok(hotels);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var hotel = await _db.Hotels.FindAsync(id);
            if (hotel == null) return NotFound();
            return Ok(hotel);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] HotelCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var hotel = new Hotel
            {
                HotelName = dto.HotelName,
                Address = dto.Address
            };

            _db.Hotels.Add(hotel);
            await _db.SaveChangesAsync();

            if (dto.Image != null && dto.Image.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath ?? "wwwroot", "images");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileExtension = Path.GetExtension(dto.Image.FileName);
                var fileName = $"hotel_{hotel.Id}{fileExtension}"; // now hotel.Id exists
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                hotel.ImageUrl = fileName;
                await _db.SaveChangesAsync();
            }

            return CreatedAtAction(nameof(GetById), new { id = hotel.Id }, hotel);
        }


        [HttpPost("search")]
        public async Task<ActionResult<IEnumerable<object>>> SearchHotels([FromBody] RoomSearchDto searchDto)
        {
            if (searchDto.FromDate > searchDto.ToDate)
                return BadRequest("FromDate must be before ToDate.");

            var numberOfDays = (searchDto.ToDate - searchDto.FromDate).TotalDays + 1;
            var rooms = await _db.Rooms
                .Where(r => r.FromDate <= searchDto.FromDate && r.ToDate >= searchDto.ToDate)
                .Include(r => r.Hotel)
                .ToListAsync();


            var hotels = rooms
                .GroupBy(r => r.Hotel)
                .Select(g => new
                {
                    HotelId = g.Key!.Id,
                    HotelName = g.Key!.HotelName,
                    Address = g.Key.Address,
                    ImageUrl = g.Key.ImageUrl,
                    Rooms = g.Select(r => new
                    {
                        r.Id,
                        r.Title,
                        r.FromDate,
                        r.ToDate,
                        r.RentPerDay,
                        NumberOfDays = numberOfDays, 
                        TotalCost = r.RentPerDay * (decimal)numberOfDays
                    })
                })
                .ToList();

            return hotels;
        }

    }
}
