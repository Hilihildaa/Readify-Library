using Library.Services.Interfaces;
using Library.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        // GET: api/book
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookDto>>> GetAllBooks()
        {
            var books = await _bookService.GetAllBooksAsync();
            return Ok(books);
        }

        // GET: api/book/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<BookDto>> GetBookById(int id)
        {
            var book = await _bookService.GetBookByIdAsync(id);
            if (book == null)
                return NotFound($"No book found with id {id}");

            return Ok(book);
        }

        // POST: api/book
        [HttpPost]
        public async Task<ActionResult<BookDto>> Create([FromBody] BookDto dto)
        {
            var created = await _bookService.AddBookAsync(dto);
            return Ok(created);
        }

        // PUT: api/book
        [HttpPut]
        public async Task<ActionResult<BookDto>> UpdateBook([FromBody] BookDto dto)
        {
            var updated = await _bookService.UpdateBookAsync(dto);
            return Ok(updated);
        }

        // DELETE: api/book/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(int id)
        {
            await _bookService.DeleteBookAsync(id);
            return NoContent();
        }
    }
}