using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;
using LibraryApi.Models;
using LibraryApi.DTOs.Author;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController(AppDbContext db) : ControllerBase
{
    private ReadAuthorDto ToReadDto(Author entity) => new ReadAuthorDto { Id = entity.Id, Id = entity.Id, Name = entity.Name, BirthDate = entity.BirthDate };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadAuthorDto>>> GetAll()
    {
        var entities = await db.Authors.OrderBy(x => x.Id).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadAuthorDto>> GetById(int id)
    {
        var entity = await db.Authors.FindAsync(id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadAuthorDto>> Create(CreateAuthorDto dto)
    {
        var entity = new Author { Name = dto.Name, BirthDate = dto.BirthDate };
        db.Authors.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateAuthorDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id must match DTO id.");
        var entity = await db.Authors.FindAsync(id);
        if (entity is null) return NotFound();
        entity.Name = dto.Name;
entity.BirthDate = dto.BirthDate;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Authors.FindAsync(id);
        if (entity is null) return NotFound();
        db.Authors.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
