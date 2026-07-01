using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Clinisys.Models;
using Clinisys.Data;

namespace Clinisys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientAttendencesController : ControllerBase
    {
        private readonly ClinisysDbContext _context;
        public PatientAttendencesController(ClinisysDbContext context)
        {
            _context = context;
        }

        // GET: api/PatientAttendence
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientAttendence>>> GetPatientAttendence()
        {
            return await _context.PatientAttendence.ToListAsync();
        }

        // GET: api/PatientAttendence/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientAttendence>> GetPatientAttendence(string id)
        {
            var patientattendence = await _context.PatientAttendence.FindAsync(id);

            if (patientattendence == null)
            {
                return NotFound();
            }

            return patientattendence;
        }

        // PUT: api/PatientAttendence/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPatientAttendence(string? id, PatientAttendence patientattendence)
        {
            if (id != patientattendence.Id)
            {
                return BadRequest();
            }

            _context.Entry(patientattendence).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PatientAttendenceExists(id))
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

        // POST: api/PatientAttendence
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PatientAttendence>> PostPatientAttendence(PatientAttendence patientattendence)
        {
            _context.PatientAttendence.Add(patientattendence);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPatientAttendence", new { id = patientattendence.Id }, patientattendence);
        }

        // DELETE: api/PatientAttendence/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatientAttendence(string? id)
        {
            var patientattendence = await _context.PatientAttendence.FindAsync(id);
            if (patientattendence == null)
            {
                return NotFound();
            }

            _context.PatientAttendence.Remove(patientattendence);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PatientAttendenceExists(string? id)
        {
            return _context.PatientAttendence.Any(e => e.Id == id);
        }
    }
}