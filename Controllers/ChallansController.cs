using IT_Asset_ManagementAPI.Data;
using IT_Asset_ManagementAPI.DTO;
using IT_Asset_ManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_Asset_ManagementAPI.Controllers
{
  

    [Route("api/[controller]")]
    [ApiController]
    public class ChallansController : ControllerBase
    {
        private readonly InventoryDbContext _context;
        public ChallansController(InventoryDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Challans>>> GetChallans()
            => await _context.Challans.Include(c => c.Asset).ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Challans>> GetChallan(int id)
            => await _context.Challans.Include(c => c.Asset).FirstOrDefaultAsync(c => c.Id == id) is Challans c ? c : NotFound();

        [HttpPost]
        public async Task<ActionResult<Challans>> CreateChallan(ChallansCreateDto dto)
        {
            var challan = new Challans
            {
                Date = dto.Date,
                AssetId = dto.AssetId,
                SerialNo = dto.SerialNo,
                MovementType = dto.MovementType,
                Quantity = dto.Quantity,
                Damaged = dto.Damaged,
                DamagedDate = dto.DamagedDate,
                Remarks = dto.Remarks
            };

            _context.Challans.Add(challan);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetChallan), new { id = challan.Id }, challan);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateChallan(int id, Challans challan)
        {
            if (id != challan.Id) return BadRequest();
            _context.Entry(challan).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteChallan(int id)
        {
            var c = await _context.Challans.FindAsync(id);
            if (c == null) return NotFound();
            _context.Challans.Remove(c);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

}
