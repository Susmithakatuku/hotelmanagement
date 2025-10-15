using hotelmanagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace hotelmanagement.Controllers
{
    public class MainController : Controller
    {
        private readonly HotelContext _context;
        public MainController(HotelContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var rooms = await _context.Rooms
                          .OrderBy(r => r.RoomId)
                          .Take(8)
                          .ToListAsync();

            return View(rooms);
        }
    }
}
