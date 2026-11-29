using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HealthcareApi.Data;
using HealthcareApi.Models;
using HealthcareApi.DTOs.Appointment;

namespace HealthcareApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentController(AppDbContext db) : ControllerBase
{
    private ReadAppointmentDto ToReadDto(Appointment entity) => new ReadAppointmentDto { PatientId = entity.PatientId, DoctorId = entity.DoctorId, AppointmentDate = entity.AppointmentDate };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadAppointmentDto>>> GetAll()
    {
        var entities = await db.Appointments.OrderBy(x => PatientId).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{patientId}/{doctorId}")]
    public async Task<ActionResult<ReadAppointmentDto>> GetById(int patientId, int doctorId)
    {
        var entity = await db.Appointments.FindAsync(new object[] { patientId, doctorId });
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadAppointmentDto>> Create(CreateAppointmentDto dto)
    {
        var entity = new Appointment { PatientId = dto.PatientId, DoctorId = dto.DoctorId, AppointmentDate = dto.AppointmentDate };
        db.Appointments.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { patientId = entity.PatientId, doctorId = entity.DoctorId }, ToReadDto(entity));
    }

    [HttpPut("{patientId}/{doctorId}")]
    public async Task<IActionResult> Update(int patientId, int doctorId, UpdateAppointmentDto dto)
    {
        if (patientId != dto.PatientId || doctorId != dto.DoctorId) return BadRequest("Route keys must match DTO keys.");
        var entity = await db.Appointments.FindAsync(new object[] { patientId, doctorId });
        if (entity is null) return NotFound();
        entity.PatientId = dto.PatientId;
entity.DoctorId = dto.DoctorId;
entity.AppointmentDate = dto.AppointmentDate;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{patientId}/{doctorId}")]
    public async Task<IActionResult> Delete(int patientId, int doctorId)
    {
        var entity = await db.Appointments.FindAsync(new object[] { patientId, doctorId });
        if (entity is null) return NotFound();
        db.Appointments.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
