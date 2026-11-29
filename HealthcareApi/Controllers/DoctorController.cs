using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthcareApi.Data;
using HealthcareApi.Models;
using HealthcareApi.DTOs.Doctor;

namespace HealthcareApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorController(AppDbContext db) : ControllerBase
{
    private ReadDoctorDto ToReadDto(Doctor entity) => new ReadDoctorDto { Id = entity.Id, Id = entity.Id, Name = entity.Name, Specialization = entity.Specialization };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadDoctorDto>>> GetAll()
    {
        var entities = await db.Doctors.OrderBy(x => x.Id).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadDoctorDto>> GetById(int id)
    {
        var entity = await db.Doctors.FindAsync(id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadDoctorDto>> Create(CreateDoctorDto dto)
    {
        var entity = new Doctor { Name = dto.Name, Specialization = dto.Specialization };
        db.Doctors.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateDoctorDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id must match DTO id.");
        var entity = await db.Doctors.FindAsync(id);
        if (entity is null) return NotFound();
        entity.Name = dto.Name;
entity.Specialization = dto.Specialization;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Doctors.FindAsync(id);
        if (entity is null) return NotFound();
        db.Doctors.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
