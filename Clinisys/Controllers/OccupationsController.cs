using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Clinisys.Models;
using Clinisys.Data;

namespace Clinisys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OccupationsController : ControllerBase
    {
        private readonly ClinisysDbContext _context;
        public OccupationsController(ClinisysDbContext context)
        {
            _context = context;
        }

        // GET: api/Occupation
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Occupation>>> GetOccupation()
        {
            return await _context.Occupation.ToListAsync();
        }

        // GET: api/Occupation/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Occupation>> GetOccupation(string id)
        {
            var occupation = await _context.Occupation.FindAsync(id);

            if (occupation == null)
            {
                return NotFound();
            }

            return occupation;
        }

        // PUT: api/Occupation/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOccupation(string? id, Occupation occupation)
        {
            if (id != occupation.Id)
            {
                return BadRequest();
            }

            _context.Entry(occupation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OccupationExists(id))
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

        // POST: api/Occupation
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Occupation>> PostOccupation(Occupation occupation)
        {
            _context.Occupation.Add(occupation);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOccupation", new { id = occupation.Id }, occupation);
        }

        // DELETE: api/Occupation/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOccupation(string? id)
        {
            var occupation = await _context.Occupation.FindAsync(id);
            if (occupation == null)
            {
                return NotFound();
            }

            _context.Occupation.Remove(occupation);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OccupationExists(string? id)
        {
            return _context.Occupation.Any(e => e.Id == id);
        }
    }
}