using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BizSmart.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendorsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public VendorsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Vendors.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(Vendor v)
        {
            _db.Vendors.Add(v);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = v.Id }, v);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var v = await _db.Vendors.FindAsync(id);
            return v is null ? NotFound() : Ok(v);
        }
    }
}
