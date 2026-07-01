using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Clinisys.Models;
using Clinisys.Data;

namespace Clinisys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingTypesController : ControllerBase
    {
        private readonly ClinisysDbContext _context;
        public BookingTypesController(ClinisysDbContext context)
        {
            _context = context;
        }

        // GET: api/BookingType
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingType>>> GetBookingType()
        {
            return await _context.BookingType.ToListAsync();
        }

        // GET: api/BookingType/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BookingType>> GetBookingType(string id)
        {
            var bookingtype = await _context.BookingType.FindAsync(id);

            if (bookingtype == null)
            {
                return NotFound();
            }

            return bookingtype;
        }

        // PUT: api/BookingType/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutBookingType(string? id, BookingType bookingtype)
        {
            if (id != bookingtype.Id)
            {
                return BadRequest();
            }

            _context.Entry(bookingtype).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingTypeExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/BookingType
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<BookingType>> PostBookingType(BookingType bookingtype)
        {
            _context.BookingType.Add(bookingtype);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBookingType", new { id = bookingtype.Id }, bookingtype);
        }

        // DELETE: api/BookingType/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBookingType(string? id)
        {
            var bookingtype = await _context.BookingType.FindAsync(id);
            if (bookingtype == null)
            {
                return NotFound();
            }

            _context.BookingType.Remove(bookingtype);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool BookingTypeExists(string? id)
        {
            return _context.BookingType.Any(e => e.Id == id);
        }
    }
}