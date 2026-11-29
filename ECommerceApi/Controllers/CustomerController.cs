using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.Data;
using ECommerceApi.Models;
using ECommerceApi.DTOs.Customer;

namespace ECommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController(AppDbContext db) : ControllerBase
{
    private ReadCustomerDto ToReadDto(Customer entity) => new ReadCustomerDto { Id = entity.Id, Id = entity.Id, Name = entity.Name, Email = entity.Email };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadCustomerDto>>> GetAll()
    {
        var entities = await db.Customers.OrderBy(x => x.Id).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadCustomerDto>> GetById(int id)
    {
        var entity = await db.Customers.FindAsync(id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadCustomerDto>> Create(CreateCustomerDto dto)
    {
        var entity = new Customer { Name = dto.Name, Email = dto.Email };
        db.Customers.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateCustomerDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id must match DTO id.");
        var entity = await db.Customers.FindAsync(id);
        if (entity is null) return NotFound();
        entity.Name = dto.Name;
entity.Email = dto.Email;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Customers.FindAsync(id);
        if (entity is null) return NotFound();
        db.Customers.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
