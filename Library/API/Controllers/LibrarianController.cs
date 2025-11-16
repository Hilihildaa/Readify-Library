using Library.Services.Interfaces;
using Library.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Library.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrarianController : ControllerBase
    {
        private readonly ILibrarianService _librarianService;

        public LibrarianController(ILibrarianService librarianService)
        {
            _librarianService = librarianService;
        }

        // GET: api/librarian
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LibrarianDto>>> GetAllLibrarians()
        {
            var librarians = await _librarianService.GetAllLibrariansAsync();
            return Ok(librarians);
        }

        // GET: api/librarian/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<LibrarianDto>> GetLibrarianById(int id)
        {
            var librarian = await _librarianService.GetLibrarianByIdAsync(id);
            if (librarian == null)
                return NotFound($"No librarian found with id {id}");
            return Ok(librarian);
        }

        // POST: api/librarian
        [HttpPost]
        public async Task<ActionResult<LibrarianDto>> AddLibrarian(LibrarianDto dto)
        {
            var added = await _librarianService.AddLibrarianAsync(dto);
            return CreatedAtAction(nameof(GetLibrarianById), new { id = added.LibrarianId }, added);
        }

        // PUT: api/librarian
        [HttpPut]
        public async Task<ActionResult<LibrarianDto>> UpdateLibrarian(LibrarianDto dto)
        {
            var updated = await _librarianService.UpdateLibrarianAsync(dto);
            return Ok(updated);
        }

        // DELETE: api/librarian/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLibrarian(int id)
        {
            await _librarianService.DeleteLibrarianAsync(id);
            return NoContent();
        }
    }
}
