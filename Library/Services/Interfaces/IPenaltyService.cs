using Library.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.Services.Interfaces
{
    public interface IPenaltyService
    {
        Task<IEnumerable<PenaltyDto>> GetAllPenaltiesAsync();
        Task<PenaltyDto?> GetPenaltyByIdAsync(int id);
        Task<PenaltyDto> AddPenaltyAsync(PenaltyDto dto);
        Task<PenaltyDto> UpdatePenaltyAsync(PenaltyDto dto);
        Task DeletePenaltyAsync(int id);
        Task<IEnumerable<PenaltyDto>> GetUnpaidPenaltiesAsync();
    }
}