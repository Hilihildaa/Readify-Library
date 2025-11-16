using System.Collections.Generic;
using System.Threading.Tasks;
using Library.DTOs;

namespace Library.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllBooksAsync();
        Task<BookDto?> GetBookByIdAsync(int id);
        Task<BookDto> AddBookAsync(BookDto dto);
        Task<BookDto> UpdateBookAsync(BookDto dto);
        Task DeleteBookAsync(int id);
    }
}