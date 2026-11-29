using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;
using LibraryApi.Models;
using LibraryApi.DTOs.Borrower;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowerController(AppDbContext db) : ControllerBase
{
    private ReadBorrowerDto ToReadDto(Borrower entity) => new ReadBorrowerDto { Id = entity.Id, Id = entity.Id, Name = entity.Name, MembershipDate = entity.MembershipDate };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadBorrowerDto>>> GetAll()
    {
        var entities = await db.Borrowers.OrderBy(x => x.Id).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadBorrowerDto>> GetById(int id)
    {
        var entity = await db.Borrowers.FindAsync(id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadBorrowerDto>> Create(CreateBorrowerDto dto)
    {
        var entity = new Borrower { Name = dto.Name, MembershipDate = dto.MembershipDate };
        db.Borrowers.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateBorrowerDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id must match DTO id.");
        var entity = await db.Borrowers.FindAsync(id);
        if (entity is null) return NotFound();
        entity.Name = dto.Name;
entity.MembershipDate = dto.MembershipDate;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Borrowers.FindAsync(id);
        if (entity is null) return NotFound();
        db.Borrowers.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
