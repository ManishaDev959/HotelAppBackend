using HotelApi.Data;
using HotelApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoomsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Room>> CreateRoom([FromBody] RoomCreateDto roomDto)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var hotel = await _context.Hotels.FindAsync(roomDto.HotelId);
            if (hotel == null)
                return BadRequest("Hotel does not exist.");

            var room = new Room
            {
                HotelId = roomDto.HotelId,
                Title = roomDto.Title,
                FromDate = roomDto.FromDate,
                ToDate = roomDto.ToDate,
                RentPerDay = roomDto.RentPerDay
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRoomById), new { id = room.Id }, room);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Room>>> GetRooms()
        {
            return await _context.Rooms.Include(r => r.Hotel).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Room>> GetRoomById(int id)
        {
            var room = await _context.Rooms.Include(r => r.Hotel)
                                           .FirstOrDefaultAsync(r => r.Id == id);
            if (room == null)
                return NotFound();

            return room;
        }

        [HttpGet("byhotel/{hotelId}")]
        public async Task<ActionResult<IEnumerable<Room>>> GetRoomsByHotel(int hotelId)
        {
            var rooms = await _context.Rooms
                                      .Where(r => r.HotelId == hotelId)
                                      .ToListAsync();
            return rooms;
        }
    }
}
