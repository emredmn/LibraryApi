using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[Route("copies")]
[ApiController]
public class CopiesController : ControllerBase
{
    private readonly LibraryContext _context;

    public CopiesController(LibraryContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Copy>>> GetCopies()
    {
        return await _context.Copies.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Copy>> GetCopy(string id)
    {
        if (!int.TryParse(id, out int copyId))
        {
            return NotFound();
        }

        var copy = await _context.Copies.FindAsync(copyId);

        if (copy == null)
        {
            return NotFound();
        }

        return copy;
    }

    [HttpPost]
    public async Task<ActionResult<Copy>> PostCopy(CopyDto copyDto)
    {
        // Validate Book exists
        if (!await _context.Books.AnyAsync(b => b.Id == copyDto.BookId))
        {
            return BadRequest("Invalid BookId");
        }

        var copy = new Copy
        {
            BookId = copyDto.BookId,
            IsAvailable = copyDto.IsAvailable
        };

        _context.Copies.Add(copy);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCopy), new { id = copy.Id }, copy);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCopy(string id, CopyDto copyDto)
    {
        if (!int.TryParse(id, out int copyId))
        {
            return NotFound();
        }

        // Id check removed

        // Validate Book exists
        if (!await _context.Books.AnyAsync(b => b.Id == copyDto.BookId))
        {
            return BadRequest("Invalid BookId");
        }

        var copy = await _context.Copies.FindAsync(copyId);
        if (copy == null)
        {
            return NotFound();
        }

        copy.BookId = copyDto.BookId;
        copy.IsAvailable = copyDto.IsAvailable;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CopyExists(copyId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCopy(string id)
    {
        if (!int.TryParse(id, out int copyId))
        {
            return NotFound();
        }

        var copy = await _context.Copies.FindAsync(copyId);
        if (copy == null)
        {
            return NotFound();
        }

        _context.Copies.Remove(copy);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CopyExists(int id)
    {
        return _context.Copies.Any(e => e.Id == id);
    }
}
