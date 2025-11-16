using System.Collections.Generic;
using System.Threading.Tasks;
using Library.DTOs;


namespace Library.Services.Interfaces
{
    public interface ILibrarianService
    {
        Task<IEnumerable<LibrarianDto>> GetAllLibrariansAsync();
        Task<LibrarianDto?> GetLibrarianByIdAsync(int id);
        Task<LibrarianDto> AddLibrarianAsync(LibrarianDto dto);
        Task<LibrarianDto> UpdateLibrarianAsync(LibrarianDto dto);
        Task DeleteLibrarianAsync(int id);
    }
}