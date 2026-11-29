using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthcareApi.Data;
using HealthcareApi.Models;
using HealthcareApi.DTOs.Patient;

namespace HealthcareApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientController(AppDbContext db) : ControllerBase
{
    private ReadPatientDto ToReadDto(Patient entity) => new ReadPatientDto { Id = entity.Id, Id = entity.Id, Name = entity.Name, DateOfBirth = entity.DateOfBirth };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadPatientDto>>> GetAll()
    {
        var entities = await db.Patients.OrderBy(x => x.Id).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReadPatientDto>> GetById(int id)
    {
        var entity = await db.Patients.FindAsync(id);
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadPatientDto>> Create(CreatePatientDto dto)
    {
        var entity = new Patient { Name = dto.Name, DateOfBirth = dto.DateOfBirth };
        db.Patients.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, ToReadDto(entity));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdatePatientDto dto)
    {
        if (id != dto.Id) return BadRequest("Route id must match DTO id.");
        var entity = await db.Patients.FindAsync(id);
        if (entity is null) return NotFound();
        entity.Name = dto.Name;
entity.DateOfBirth = dto.DateOfBirth;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await db.Patients.FindAsync(id);
        if (entity is null) return NotFound();
        db.Patients.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
