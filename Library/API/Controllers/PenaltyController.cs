using Library.DTOs;
using Library.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PenaltyController : ControllerBase
    {
        private readonly IPenaltyService _penaltyService;

        public PenaltyController(IPenaltyService penaltyService)
        {
            _penaltyService = penaltyService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PenaltyDto>>> GetAll()
        {
            var penalties = await _penaltyService.GetAllPenaltiesAsync();
            return Ok(penalties);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PenaltyDto>> GetById(int id)
        {
            var penalty = await _penaltyService.GetPenaltyByIdAsync(id);
            if (penalty == null)
                return NotFound();
            return Ok(penalty);
        }

        [HttpPost]
        public async Task<ActionResult<PenaltyDto>> Add(PenaltyDto dto)
        {
            var added = await _penaltyService.AddPenaltyAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = added.Id }, added);
        }

        [HttpPut]
        public async Task<ActionResult<PenaltyDto>> Update(PenaltyDto dto)
        {
            var updated = await _penaltyService.UpdatePenaltyAsync(dto);
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _penaltyService.DeletePenaltyAsync(id);
            return NoContent();
        }

        [HttpGet("unpaid")]
        public async Task<ActionResult<IEnumerable<PenaltyDto>>> GetUnpaid()
        {
            var penalties = await _penaltyService.GetUnpaidPenaltiesAsync();
            return Ok(penalties);
        }
    }
}