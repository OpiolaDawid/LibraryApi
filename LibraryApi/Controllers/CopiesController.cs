using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApi.Data;
using LibraryApi.Models;

namespace LibraryApi.Controllers
{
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
        public async Task<ActionResult<Copy>> GetCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);
            if (copy == null) return NotFound();
            return copy;
        }

        [HttpPost]
        public async Task<ActionResult<Copy>> PostCopy(CopyDto dto)
        {
            var book = await _context.Books.FindAsync(dto.bookId);
            if (book == null) return BadRequest();

            var copy = new Copy
            {
                bookId = dto.bookId,
                inventory_number = dto.inventory_number
            };

            _context.Copies.Add(copy);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCopy), new { id = copy.id }, copy);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCopy(int id)
        {
            var copy = await _context.Copies.FindAsync(id);
            if (copy == null) return NotFound();

            _context.Copies.Remove(copy);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
