using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[Route("books")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _context;

    public BooksController(LibraryContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Book>>> GetBooks([FromQuery] int? authorId)
    {
        var query = _context.Books.Include(b => b.Author).AsQueryable();

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        return await query.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Book>> GetBook(string id)
    {
        if (!int.TryParse(id, out int bookId))
        {
            return NotFound();
        }

        var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == bookId);

        if (book == null)
        {
            return NotFound();
        }

        return book;
    }

    [HttpPost]
    public async Task<ActionResult<Book>> PostBook(BookDto bookDto)
    {
        // Validate Author exists
        if (!await _context.Authors.AnyAsync(a => a.Id == bookDto.AuthorId))
        {
            return BadRequest("Invalid AuthorId");
        }

        var book = new Book
        {
            Title = bookDto.Title,
            Year = bookDto.Year,
            AuthorId = bookDto.AuthorId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // Reload to get Author info for response
        await _context.Entry(book).Reference(b => b.Author).LoadAsync();

        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, book);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutBook(string id, BookDto bookDto)
    {
        if (!int.TryParse(id, out int bookId))
        {
            return NotFound();
        }

        // Id check removed

        // Validate Author exists
        if (!await _context.Authors.AnyAsync(a => a.Id == bookDto.AuthorId))
        {
            return BadRequest("Invalid AuthorId");
        }

        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
        {
            return NotFound();
        }

        book.Title = bookDto.Title;
        book.Year = bookDto.Year;
        book.AuthorId = bookDto.AuthorId;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!BookExists(bookId))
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
    public async Task<IActionResult> DeleteBook(string id)
    {
        if (!int.TryParse(id, out int bookId))
        {
            return NotFound();
        }

        var book = await _context.Books.FindAsync(bookId);
        if (book == null)
        {
            return NotFound();
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool BookExists(int id)
    {
        return _context.Books.Any(e => e.Id == id);
    }
}
