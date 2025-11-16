using System.Collections.Generic;
using System.Threading.Tasks;
using Library.DTOs;

namespace Library.Services.Interfaces
{
    public interface IBorrowService
    {
        Task<IEnumerable<BorrowDto>> GetAllBorrowsAsync();
        Task<BorrowDto?> GetBorrowByIdAsync(int id);
        Task<BorrowDto> AddBorrowAsync(BorrowDto dto);
        Task<BorrowDto> UpdateBorrowAsync(BorrowDto dto);
        Task DeleteBorrowAsync(int id);
    }
}