using LibraryApi.Data;
using LibraryApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers;

[ApiController]
[Route("authors")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryContext _db;
    public AuthorsController(LibraryContext db) => _db = db;

    private static AuthorDto ToDto(Author a) =>
        new() { Id = a.Id, FirstName = a.FirstName, LastName = a.LastName };

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll() =>
        Ok((await _db.Authors.AsNoTracking().ToListAsync()).Select(ToDto));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> Get(int id)
    {
        var a = await _db.Authors.FindAsync(id);
        return a == null ? NotFound() : Ok(ToDto(a));
    }

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> Create(AuthorInputDto dto)
    {
        var a = new Author { FirstName = dto.FirstName!, LastName = dto.LastName! };
        _db.Authors.Add(a);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = a.Id }, ToDto(a));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, AuthorInputDto dto)
    {
        var a = await _db.Authors.FindAsync(id);
        if (a == null) return NotFound();
        a.FirstName = dto.FirstName!;
        a.LastName = dto.LastName!;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var a = await _db.Authors.FindAsync(id);
        if (a == null) return NotFound();
        _db.Authors.Remove(a);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}