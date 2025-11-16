using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Data.Repositories.Interfaces;
using Library.DTOs;
using Library.Models.Entities;
using Library.Services.Interfaces;
using System;

namespace Library.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        // گرفتن همه کتاب‌ها
        public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
        {
            var books = await _bookRepository.GetAllAsync();
            return books.Select(MapToDto);
        }

        // گرفتن کتاب با ID
        public async Task<BookDto?> GetBookByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            return book == null ? null : MapToDto(book);
        }

        //  افزودن کتاب با بررسی تکراری نبودن (عنوان و نویسنده)
        public async Task<BookDto> AddBookAsync(BookDto dto)
        {
            var allBooks = await _bookRepository.GetAllAsync();
            if (allBooks.Any(b => b.Title == dto.Title && b.Author == dto.Author))
                throw new Exception("❌ This book already exists in the library.");

            var book = MapToEntity(dto);
            await _bookRepository.AddAsync(book);
            return MapToDto(book);
        }

        //  ویرایش کتاب
        public async Task<BookDto> UpdateBookAsync(BookDto dto)
        {
            var book = MapToEntity(dto);
            await _bookRepository.UpdateAsync(book);
            return MapToDto(book);
        }

        //  حذف کتاب
        public async Task DeleteBookAsync(int id)
        {
            await _bookRepository.DeleteAsync(id);
        }

        // 🔄 Mapping
        private BookDto MapToDto(Book book)
        {
            return new BookDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                Description = book.Description,
                PublicationDate = book.PublicationDate,
                CategoryId = book.CategoryId,
                PublisherId = book.PublisherId,
                IsAvailable = book.IsAvailable
            };
        }

        private Book MapToEntity(BookDto dto)
        {
            return new Book
            {
                BookId = dto.BookId,
                Title = dto.Title,
                Author = dto.Author,
                Description = dto.Description,
                PublicationDate = dto.PublicationDate,
                CategoryId = dto.CategoryId,
                PublisherId = dto.PublisherId,
                IsAvailable = dto.IsAvailable
            };
        }
    }
}
