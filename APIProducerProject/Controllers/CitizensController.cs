using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using APIProducerProject.Data;
using APIProducerProject.Model;
using Microsoft.AspNetCore.Authorization;

namespace APIProducerProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitizensController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CitizensController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Citizens
        [HttpGet]
       // [Authorize]
        public async Task<ActionResult<IEnumerable<Citizens>>> GetCitizen()
        {
            return await _context.Citizen.ToListAsync();
        }

        // GET: api/Citizens/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Citizens>> GetCitizens(int id)
        {
            var citizens = await _context.Citizen.FindAsync(id);

            if (citizens == null)
            {
                return NotFound();
            }

            return citizens;
        }

        // PUT: api/Citizens/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCitizens(int id, Citizens citizens)
        {
            if (id != citizens.Nat_id)
            {
                return BadRequest();
            }

            _context.Entry(citizens).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitizensExists(id))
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


        [HttpPut("{id}/{IsMarrid}")]
        public async Task<IActionResult> UpdateIsMarrid(int id,  bool IsMarrid)
        {
            var citizen = await _context.Citizen.FindAsync(id);

            if (citizen == null)
            {
                return NotFound();
            }

            citizen.IsMarrid = IsMarrid == true;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitizensExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok(new { message = "IsMarrid updated successfully" });
        }


        // POST: api/Citizens
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Citizens>> PostCitizens(Citizens citizens)
        {
            _context.Citizen.Add(citizens);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCitizens", new { id = citizens.Nat_id }, citizens);
        }

        // DELETE: api/Citizens/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCitizens(int id)
        {
            var citizens = await _context.Citizen.FindAsync(id);
            if (citizens == null)
            {
                return NotFound();
            }

            _context.Citizen.Remove(citizens);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CitizensExists(int id)
        {
            return _context.Citizen.Any(e => e.Nat_id == id);
        }
    }
}
