using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("books")]
public class BooksController : ControllerBase
{
    private readonly LibraryContext _db;
    public BooksController(LibraryContext db) => _db = db;

    private static BookDto ToDto(Book b) => new()
    {
        Id = b.Id, Title = b.Title, Year = b.Year,
        Author = new AuthorDto { Id = b.Author.Id, FirstName = b.Author.FirstName, LastName = b.Author.LastName }
    };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll([FromQuery] int? authorId)
    {
        var q = _db.Books.Include(b => b.Author).AsNoTracking().AsQueryable();
        if (authorId.HasValue) q = q.Where(b => b.AuthorId == authorId.Value);
        return Ok((await q.ToListAsync()).Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> Get(int id)
    {
        var b = await _db.Books.Include(x => x.Author).FirstOrDefaultAsync(x => x.Id == id);
        return b == null ? NotFound() : Ok(ToDto(b));
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(BookInputDto dto)
    {
        var author = await _db.Authors.FindAsync(dto.AuthorId);
        if (author == null)
        {
            ModelState.AddModelError("authorId", "Author does not exist.");
            return ValidationProblem(ModelState);
        }
        var b = new Book { Title = dto.Title!, Year = dto.Year, Author = author };
        _db.Books.Add(b);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = b.Id }, ToDto(b));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, BookInputDto dto)
    {
        var b = await _db.Books.FindAsync(id);
        if (b == null) return NotFound();
        var author = await _db.Authors.FindAsync(dto.AuthorId);
        if (author == null)
        {
            ModelState.AddModelError("authorId", "Author does not exist.");
            return ValidationProblem(ModelState);
        }
        b.Title = dto.Title!;
        b.Year = dto.Year;
        b.Author = author;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var b = await _db.Books.FindAsync(id);
        if (b == null) return NotFound();
        _db.Books.Remove(b);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}