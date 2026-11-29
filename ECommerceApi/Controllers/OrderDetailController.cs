using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerceApi.Data;
using ECommerceApi.Models;
using ECommerceApi.DTOs.OrderDetail;

namespace ECommerceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderDetailController(AppDbContext db) : ControllerBase
{
    private ReadOrderDetailDto ToReadDto(OrderDetail entity) => new ReadOrderDetailDto { OrderId = entity.OrderId, ProductId = entity.ProductId, Quantity = entity.Quantity };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadOrderDetailDto>>> GetAll()
    {
        var entities = await db.OrderDetails.OrderBy(x => OrderId).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{orderId}/{productId}")]
    public async Task<ActionResult<ReadOrderDetailDto>> GetById(int orderId, int productId)
    {
        var entity = await db.OrderDetails.FindAsync(new object[] { orderId, productId });
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadOrderDetailDto>> Create(CreateOrderDetailDto dto)
    {
        var entity = new OrderDetail { OrderId = dto.OrderId, ProductId = dto.ProductId, Quantity = dto.Quantity };
        db.OrderDetails.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { orderId = entity.OrderId, productId = entity.ProductId }, ToReadDto(entity));
    }

    [HttpPut("{orderId}/{productId}")]
    public async Task<IActionResult> Update(int orderId, int productId, UpdateOrderDetailDto dto)
    {
        if (orderId != dto.OrderId || productId != dto.ProductId) return BadRequest("Route keys must match DTO keys.");
        var entity = await db.OrderDetails.FindAsync(new object[] { orderId, productId });
        if (entity is null) return NotFound();
        entity.OrderId = dto.OrderId;
entity.ProductId = dto.ProductId;
entity.Quantity = dto.Quantity;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{orderId}/{productId}")]
    public async Task<IActionResult> Delete(int orderId, int productId)
    {
        var entity = await db.OrderDetails.FindAsync(new object[] { orderId, productId });
        if (entity is null) return NotFound();
        db.OrderDetails.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
