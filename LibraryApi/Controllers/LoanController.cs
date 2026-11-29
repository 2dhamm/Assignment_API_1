using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;
using LibraryApi.Models;
using LibraryApi.DTOs.Loan;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoanController(AppDbContext db) : ControllerBase
{
    private ReadLoanDto ToReadDto(Loan entity) => new ReadLoanDto { BookId = entity.BookId, BorrowerId = entity.BorrowerId, LoanDate = entity.LoanDate, ReturnDate = entity.ReturnDate };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReadLoanDto>>> GetAll()
    {
        var entities = await db.Loans.OrderBy(x => BookId).ToListAsync();
        return Ok(entities.Select(ToReadDto));
    }

    [HttpGet("{bookId}/{borrowerId}")]
    public async Task<ActionResult<ReadLoanDto>> GetById(int bookId, int borrowerId)
    {
        var entity = await db.Loans.FindAsync(new object[] { bookId, borrowerId });
        if (entity is null) return NotFound();
        return Ok(ToReadDto(entity));
    }

    [HttpPost]
    public async Task<ActionResult<ReadLoanDto>> Create(CreateLoanDto dto)
    {
        var entity = new Loan { BookId = dto.BookId, BorrowerId = dto.BorrowerId, LoanDate = dto.LoanDate, ReturnDate = dto.ReturnDate };
        db.Loans.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { bookId = entity.BookId, borrowerId = entity.BorrowerId }, ToReadDto(entity));
    }

    [HttpPut("{bookId}/{borrowerId}")]
    public async Task<IActionResult> Update(int bookId, int borrowerId, UpdateLoanDto dto)
    {
        if (bookId != dto.BookId || borrowerId != dto.BorrowerId) return BadRequest("Route keys must match DTO keys.");
        var entity = await db.Loans.FindAsync(new object[] { bookId, borrowerId });
        if (entity is null) return NotFound();
        entity.BookId = dto.BookId;
entity.BorrowerId = dto.BorrowerId;
entity.LoanDate = dto.LoanDate;
entity.ReturnDate = dto.ReturnDate;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{bookId}/{borrowerId}")]
    public async Task<IActionResult> Delete(int bookId, int borrowerId)
    {
        var entity = await db.Loans.FindAsync(new object[] { bookId, borrowerId });
        if (entity is null) return NotFound();
        db.Loans.Remove(entity);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
