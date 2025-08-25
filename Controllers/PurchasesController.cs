using IT_Asset_ManagementAPI.Data;
using IT_Asset_ManagementAPI.DTO;
using IT_Asset_ManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IT_Asset_ManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PurchasesController : ControllerBase
    {
        private readonly InventoryDbContext _context;

        public PurchasesController(InventoryDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Purchase>>> GetPurchases()
            => await _context.Purchases.Include(p => p.Asset).ToListAsync();

        [HttpGet("{id}")]
        public async Task<ActionResult<Purchase>> GetPurchase(int id)
            => await _context.Purchases.Include(p => p.Asset)
                                       .FirstOrDefaultAsync(p => p.Id == id)
                                       is Purchase p ? p : NotFound();

        [HttpPost]
        public async Task<ActionResult<Purchase>> CreatePurchase(PurchasesCreateDto dto)
        {
            var purchase = new Purchase
            {
                Date = dto.Date,
                AssetId = dto.AssetId,
                Quantity = dto.Quantity,
                Rate = dto.Rate,
                InvoiceNo = dto.InvoiceNo,
                Damaged = dto.Damaged,
                DamagedDate = dto.DamagedDate,
                Remarks = dto.Remarks
            };
            _context.Purchases.Add(purchase);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPurchase), new { id = purchase.Id }, purchase);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePurchase(int id, Purchase purchase)
        {
            if (id != purchase.Id) return BadRequest();
            _context.Entry(purchase).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePurchase(int id)
        {
            var p = await _context.Purchases.FindAsync(id);
            if (p == null) return NotFound();
            _context.Purchases.Remove(p);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
