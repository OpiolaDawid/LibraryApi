using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;
using LibraryApi.Models;

namespace LibraryApi.Controllers
{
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
            var query = _context.Books.Include(b => b.author).AsQueryable();

            if (authorId.HasValue)
            {
                query = query.Where(b => b.authorId == authorId.Value);
            }

            return await query.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(long id) 
        {
            var book = await _context.Books.Include(b => b.author).FirstOrDefaultAsync(b => b.id == id);
            if (book == null) return NotFound();
            return book;
        }

        [HttpPost]
        public async Task<ActionResult<Book>> PostBook(BookDto dto)
        {
            if (dto.year < 0) return BadRequest();
            if (string.IsNullOrEmpty(dto.title)) return BadRequest();

            var author = await _context.Authors.FindAsync(dto.authorId);
            if (author == null) return BadRequest();

            var book = new Book
            {
                title = dto.title,
                year = dto.year,
                authorId = dto.authorId,
                author = author
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBook), new { id = book.id }, book);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBook(long id, BookDto dto) 
        {
            if (dto.year < 0) return BadRequest();
            if (string.IsNullOrEmpty(dto.title)) return BadRequest();

            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            var author = await _context.Authors.FindAsync(dto.authorId);
            if (author == null) return BadRequest();

            book.title = dto.title;
            book.year = dto.year;
            book.authorId = dto.authorId;
            book.author = author;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(long id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
