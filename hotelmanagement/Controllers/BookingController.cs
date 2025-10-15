using hotelmanagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System;

namespace hotelmanagement.Controllers
{
    public class BookingController : Controller
    {
        private readonly HotelContext _context;

        public BookingController(HotelContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Create(int roomId)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            return View(room);
        }

        [HttpPost]
        public async Task<IActionResult> Create(int roomId, int userId, DateTime checkIn, DateTime checkOut)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            if (room == null) return NotFound();

            var booking = new Booking
            {
                UserId = userId,
                RoomId = roomId,
                CheckIn = checkIn,
                CheckOut = checkOut,
                TotalAmount = (decimal)(checkOut - checkIn).TotalDays * room.Price
            };

            _context.Bookings.Add(booking);
            room.Status = "Booked";
            await _context.SaveChangesAsync();

            return RedirectToAction("Confirm", new { id = booking.BookingId });
        }

        public async Task<IActionResult> Confirm(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            return View(booking);
        }
    }
}
