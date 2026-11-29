using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.Data;
using ECommerceApi.Models;
using ECommerceApi.DTOs.Category;

namespace ECommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController(AppDbContext db) : ControllerBase
{
    private ReadCategoryDto ToReadDto(Category entity) => new ReadCategoryDto { Id = entity.Id, Id = entity.Id, Name = entity.Name };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadCategoryDto>>> GetAll()
    {
        var entities = await db.Categories.OrderBy(x => x.Id).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadCategoryDto>> GetById(int id)
    {
        var entity = await db.Categories.FindAsync(id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadCategoryDto>> Create(CreateCategoryDto dto)
    {
        var entity = new Category { Name = dto.Name };
        db.Categories.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCategoryDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id must match DTO id.");
        var entity = await db.Categories.FindAsync(id);
        if (entity is null) return NotFound();
        entity.Name = dto.Name;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Categories.FindAsync(id);
        if (entity is null) return NotFound();
        db.Categories.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
