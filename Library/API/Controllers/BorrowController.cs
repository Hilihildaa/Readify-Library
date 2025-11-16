using Library.Services.Interfaces;
using Library.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowController : ControllerBase
    {
        private readonly IBorrowService _borrowService;

        public BorrowController(IBorrowService borrowService)
        {
            _borrowService = borrowService;
        }

        // GET: api/borrow
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BorrowDto>>> GetAllBorrows()
        {
            var borrows = await _borrowService.GetAllBorrowsAsync();
            return Ok(borrows);
        }

        // GET: api/borrow/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<BorrowDto>> GetBorrowById(int id)
        {
            var borrow = await _borrowService.GetBorrowByIdAsync(id);
            if (borrow == null)
                return NotFound($"No borrow found with id {id}");
            return Ok(borrow);
        }

        // POST: api/borrow
        [HttpPost]
        public async Task<ActionResult<BorrowDto>> AddBorrow(BorrowDto dto)
        {
            var added = await _borrowService.AddBorrowAsync(dto);
            return CreatedAtAction(nameof(GetBorrowById), new { id = added.BorrowId }, added);
        }

        // PUT: api/borrow
        [HttpPut]
        public async Task<ActionResult<BorrowDto>> UpdateBorrow(BorrowDto dto)
        {
            var updated = await _borrowService.UpdateBorrowAsync(dto);
            return Ok(updated);
        }

        // DELETE: api/borrow/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBorrow(int id)
        {
            await _borrowService.DeleteBorrowAsync(id);
            return NoContent();
        }
    }
}