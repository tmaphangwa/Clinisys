using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Clinisys.Models;
using Clinisys.Data;

namespace Clinisys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IllnessesController : ControllerBase
    {
        private readonly ClinisysDbContext _context;
        public IllnessesController(ClinisysDbContext context)
        {
            _context = context;
        }

        // GET: api/Illness
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Illness>>> GetIllness()
        {
            return await _context.Illness.ToListAsync();
        }

        // GET: api/Illness/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Illness>> GetIllness(string id)
        {
            var illness = await _context.Illness.FindAsync(id);

            if (illness == null)
            {
                return NotFound();
            }

            return illness;
        }

        // PUT: api/Illness/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIllness(string? id, Illness illness)
        {
            if (id != illness.Id)
            {
                return BadRequest();
            }

            _context.Entry(illness).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IllnessExists(id))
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

        // POST: api/Illness
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Illness>> PostIllness(Illness illness)
        {
            _context.Illness.Add(illness);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetIllness", new { id = illness.Id }, illness);
        }

        // DELETE: api/Illness/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIllness(string? id)
        {
            var illness = await _context.Illness.FindAsync(id);
            if (illness == null)
            {
                return NotFound();
            }

            _context.Illness.Remove(illness);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool IllnessExists(string? id)
        {
            return _context.Illness.Any(e => e.Id == id);
        }
    }
}