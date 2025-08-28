using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PublicAddressingAPI.Models;

namespace PublicAddressingAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PublicAddressingController : ControllerBase
    {
        private readonly PublicAddressingDBContext _context;

        public PublicAddressingController(PublicAddressingDBContext context)
        {
            _context = context;
        }

        // --------------------------
        // Read All
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PublicAddressing>>> GetAll()
        {
            return await _context.PublicAddressings
                                 .OrderByDescending(p => p.CreateDate)
                                 .ToListAsync();
        }

        // --------------------------
        // Read By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<PublicAddressing>> GetById(int id)
        {
            var item = await _context.PublicAddressings.FindAsync(id);
            if (item == null)
                return NotFound();
            return item;
        }

        // --------------------------
        // Create
        [HttpPost]
        public async Task<ActionResult<PublicAddressing>> Create(PublicAddressing publicAddressing)
        {
            publicAddressing.CreateDate = DateTime.Now;
            _context.PublicAddressings.Add(publicAddressing);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = publicAddressing.PublicAddressingId }, publicAddressing);
        }

        // --------------------------
        // Update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PublicAddressing updated)
        {
            if (id != updated.PublicAddressingId)
                return BadRequest();

            var existing = await _context.PublicAddressings.FindAsync(id);
            if (existing == null)
                return NotFound();

            // עדכון שדות
            existing.AddresserName = updated.AddresserName;
            existing.AddresserPhone = updated.AddresserPhone;
            existing.AddresserEmail = updated.AddresserEmail;
            existing.UnitId = updated.UnitId;
            existing.Unit = null;
            existing.Description = updated.Description;
            // CreateDate נשאר כמו שהוא או אפשר לעדכן לפי צורך

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // --------------------------
        // Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _context.PublicAddressings.FindAsync(id);
            if (existing == null)
                return NotFound();

            _context.PublicAddressings.Remove(existing);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
