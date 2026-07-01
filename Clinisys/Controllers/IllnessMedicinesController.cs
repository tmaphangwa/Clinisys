using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Clinisys.Models;
using Clinisys.Data;

namespace Clinisys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IllnessMedicinesController : ControllerBase
    {
        private readonly ClinisysDbContext _context;
        public IllnessMedicinesController(ClinisysDbContext context)
        {
            _context = context;
        }

        // GET: api/IllnessMedicine
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IllnessMedicine>>> GetIllnessMedicine()
        {
            return await _context.IllnessMedicine.ToListAsync();
        }

        // GET: api/IllnessMedicine/5
        [HttpGet("{id}")]
        public async Task<ActionResult<IllnessMedicine>> GetIllnessMedicine(string id)
        {
            var illnessmedicine = await _context.IllnessMedicine.FindAsync(id);

            if (illnessmedicine == null)
            {
                return NotFound();
            }

            return illnessmedicine;
        }

        // PUT: api/IllnessMedicine/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutIllnessMedicine(string? id, IllnessMedicine illnessmedicine)
        {
            if (id != illnessmedicine.Id)
            {
                return BadRequest();
            }

            _context.Entry(illnessmedicine).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IllnessMedicineExists(id))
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

        // POST: api/IllnessMedicine
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<IllnessMedicine>> PostIllnessMedicine(IllnessMedicine illnessmedicine)
        {
            _context.IllnessMedicine.Add(illnessmedicine);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetIllnessMedicine", new { id = illnessmedicine.Id }, illnessmedicine);
        }

        // DELETE: api/IllnessMedicine/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIllnessMedicine(string? id)
        {
            var illnessmedicine = await _context.IllnessMedicine.FindAsync(id);
            if (illnessmedicine == null)
            {
                return NotFound();
            }

            _context.IllnessMedicine.Remove(illnessmedicine);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool IllnessMedicineExists(string? id)
        {
            return _context.IllnessMedicine.Any(e => e.Id == id);
        }
    }
}