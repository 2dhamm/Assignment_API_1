using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.Data;
using ECommerceApi.Models;
using ECommerceApi.DTOs.Product;

namespace ECommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController(AppDbContext db) : ControllerBase
{
    private ReadProductDto ToReadDto(Product entity) => new ReadProductDto { Id = entity.Id, Id = entity.Id, Name = entity.Name, Price = entity.Price, CategoryId = entity.CategoryId };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadProductDto>>> GetAll()
    {
        var entities = await db.Products.OrderBy(x => x.Id).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadProductDto>> GetById(int id)
    {
        var entity = await db.Products.FindAsync(id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadProductDto>> Create(CreateProductDto dto)
    {
        var entity = new Product { Name = dto.Name, Price = dto.Price, CategoryId = dto.CategoryId };
        db.Products.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id must match DTO id.");
        var entity = await db.Products.FindAsync(id);
        if (entity is null) return NotFound();
        entity.Name = dto.Name;
entity.Price = dto.Price;
entity.CategoryId = dto.CategoryId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Products.FindAsync(id);
        if (entity is null) return NotFound();
        db.Products.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
