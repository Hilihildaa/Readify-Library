using System.Collections.Generic;
using System.Threading.Tasks;
using Library.DTOs;

namespace Library.Services.Interfaces
{
    public interface IReservationService
    {
        Task<IEnumerable<ReservationDto>> GetAllReservationsAsync();
        Task<ReservationDto?> GetReservationByIdAsync(int id);
        Task<ReservationDto> AddReservationAsync(ReservationDto dto);
        Task<ReservationDto> UpdateReservationAsync(ReservationDto dto);
        Task DeleteReservationAsync(int id);
    }
}