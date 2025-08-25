using IT_Asset_ManagementAPI.Data;
using IT_Asset_ManagementAPI.DTO;
using IT_Asset_ManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_Asset_ManagementAPI.Controllers
{
    

    [Route("api/[controller]")]
    [ApiController]
    public class OpeningEntryController : ControllerBase
    {
        private readonly InventoryDbContext _context;
        public OpeningEntryController(InventoryDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OpeningEntry>>> GetOpenings()
            => await _context.OpeningEntries.Include(o => o.Asset).ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<OpeningEntry>> GetOpening(int id)
            => await _context.OpeningEntries.Include(o => o.Asset).FirstOrDefaultAsync(o => o.Id == id) is OpeningEntry o ? o : NotFound();
        [HttpPost]
        public async Task<ActionResult<OpeningEntry>> CreateOpening(OpeningEntryCreateDto dto)
        {
            var opening = new OpeningEntry
            {
                AssetId = dto.AssetId,
                Description = dto.Description,
                Capacity = dto.Capacity,
                Quantity = dto.Quantity,
                Rate = dto.Rate,
                Damaged = dto.Damaged,
                DamagedDate = dto.DamagedDate,
                Remarks = dto.Remarks
            };

            _context.OpeningEntries.Add(opening);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetOpening), new { id = opening.Id }, opening);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOpening(int id, OpeningEntry opening)
        {
            if (id != opening.Id) return BadRequest();
            _context.Entry(opening).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOpening(int id)
        {
            var o = await _context.OpeningEntries.FindAsync(id);
            if (o == null) return NotFound();
            _context.OpeningEntries.Remove(o);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

}
