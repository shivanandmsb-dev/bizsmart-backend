using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BizSmart.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public BookingsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Bookings.Include(b=>b.Vendor).Include(b=>b.Customer).ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(Booking b)
        {
            _db.Bookings.Add(b);
            await _db.SaveChangesAsync();
            return Created("", b);
        }
    }
}
