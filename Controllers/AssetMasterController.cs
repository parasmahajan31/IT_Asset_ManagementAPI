// Controllers/AssetMasterController.cs
using IT_Asset_ManagementAPI.Data;
using IT_Asset_ManagementAPI.DTO;
using IT_Asset_ManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class AssetMasterController : ControllerBase
{
    private readonly InventoryDbContext _db;
    public AssetMasterController(InventoryDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<AssetMaster>>> Get()
        => await _db.AssetMasters.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AssetMaster>> Get(int id)
        => await _db.AssetMasters.FindAsync(id) is { } row ? row : NotFound();

    [HttpPost]
    public async Task<ActionResult<AssetMaster>> Post([FromBody] AssetMasterCreateDto dto)
    {
        var row = new AssetMaster
        {
            Name = dto.Name,
            Product = dto.Product,
            Brand = dto.Brand,
            Model = dto.Model,
            Warranty = dto.Warranty,
            ProductType = dto.ProductType
        };
        _db.AssetMasters.Add(row);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = row.Id }, row);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var row = await _db.AssetMasters.FindAsync(id);
        if (row is null) return NotFound();
        _db.AssetMasters.Remove(row);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
