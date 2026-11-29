using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;
using LibraryApi.Models;
using LibraryApi.DTOs.Book;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController(AppDbContext db) : ControllerBase
{
    private ReadBookDto ToReadDto(Book entity) => new ReadBookDto { Id = entity.Id, Id = entity.Id, Title = entity.Title, ISBN = entity.ISBN, AuthorId = entity.AuthorId };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadBookDto>>> GetAll()
    {
        var entities = await db.Books.OrderBy(x => x.Id).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadBookDto>> GetById(int id)
    {
        var entity = await db.Books.FindAsync(id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadBookDto>> Create(CreateBookDto dto)
    {
        var entity = new Book { Title = dto.Title, ISBN = dto.ISBN, AuthorId = dto.AuthorId };
        db.Books.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBookDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id must match DTO id.");
        var entity = await db.Books.FindAsync(id);
        if (entity is null) return NotFound();
        entity.Title = dto.Title;
entity.ISBN = dto.ISBN;
entity.AuthorId = dto.AuthorId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Books.FindAsync(id);
        if (entity is null) return NotFound();
        db.Books.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
