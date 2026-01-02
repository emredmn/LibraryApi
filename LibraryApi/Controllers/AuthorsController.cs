using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[Route("authors")]
[ApiController]
public class AuthorsController : ControllerBase
{
    private readonly LibraryContext _context;

    public AuthorsController(LibraryContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Author>>> GetAuthors()
    {
        return await _context.Authors.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Author>> GetAuthor(string id)
    {
        if (!int.TryParse(id, out int authorId))
        {
            return NotFound();
        }

        var author = await _context.Authors.FindAsync(authorId);

        if (author == null)
        {
            return NotFound();
        }

        return author;
    }

    [HttpPost]
    public async Task<ActionResult<Author>> PostAuthor(AuthorDto authorDto)
    {
        var author = new Author
        {
            FirstName = authorDto.FirstName,
            LastName = authorDto.LastName
        };

        _context.Authors.Add(author);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAuthor), new { id = author.Id }, author);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutAuthor(string id, AuthorDto authorDto)
    {
        if (!int.TryParse(id, out int authorId))
        {
            // If ID is not a valid integer (e.g. huge number or string), it definitely doesn't exist.
            return NotFound();
        }

// Body ID check removed as AuthorDto no longer binds it. URL ID is the source of truth.

        var author = await _context.Authors.FindAsync(authorId);
        if (author == null)
        {
            return NotFound();
        }

        author.FirstName = authorDto.FirstName;
        author.LastName = authorDto.LastName;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AuthorExists(authorId))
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
    public async Task<IActionResult> DeleteAuthor(string id)
    {
        if (!int.TryParse(id, out int authorId))
        {
            return NotFound();
        }

        var author = await _context.Authors.FindAsync(authorId);
        if (author == null)
        {
            return NotFound();
        }

        _context.Authors.Remove(author);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AuthorExists(int id)
    {
        return _context.Authors.Any(e => e.Id == id);
    }
}
