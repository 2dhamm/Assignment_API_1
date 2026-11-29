using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.Data;
using ECommerceApi.Models;
using ECommerceApi.DTOs.Order;

namespace ECommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController(AppDbContext db) : ControllerBase
{
    private ReadOrderDto ToReadDto(Order entity) => new ReadOrderDto { Id = entity.Id, Id = entity.Id, OrderDate = entity.OrderDate, CustomerId = entity.CustomerId };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadOrderDto>>> GetAll()
    {
        var entities = await db.Orders.OrderBy(x => x.Id).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadOrderDto>> GetById(int id)
    {
        var entity = await db.Orders.FindAsync(id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadOrderDto>> Create(CreateOrderDto dto)
    {
        var entity = new Order { OrderDate = dto.OrderDate, CustomerId = dto.CustomerId };
        db.Orders.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateOrderDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id must match DTO id.");
        var entity = await db.Orders.FindAsync(id);
        if (entity is null) return NotFound();
        entity.OrderDate = dto.OrderDate;
entity.CustomerId = dto.CustomerId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Orders.FindAsync(id);
        if (entity is null) return NotFound();
        db.Orders.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
