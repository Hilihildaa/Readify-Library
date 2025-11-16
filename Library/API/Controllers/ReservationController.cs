using Library.Services.Interfaces;
using Library.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        // GET: api/reservation
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReservationDto>>> GetAllReservations()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();
            return Ok(reservations);
        }

        // GET: api/reservation/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ReservationDto>> GetReservationById(int id)
        {
            var reservation = await _reservationService.GetReservationByIdAsync(id);
            if (reservation == null)
                return NotFound($"No reservation found with id {id}");
            return Ok(reservation);
        }

        // POST: api/reservation
        [HttpPost]
        public async Task<ActionResult<ReservationDto>> AddReservation(ReservationDto dto)
        {
            var added = await _reservationService.AddReservationAsync(dto);
            return CreatedAtAction(nameof(GetReservationById), new { id = added.ReservationId }, added);
        }

        // PUT: api/reservation
        [HttpPut]
        public async Task<ActionResult<ReservationDto>> UpdateReservation(ReservationDto dto)
        {
            var updated = await _reservationService.UpdateReservationAsync(dto);
            return Ok(updated);
        }

        // DELETE: api/reservation/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReservation(int id)
        {
            await _reservationService.DeleteReservationAsync(id);
            return NoContent();
        }
    }
}
