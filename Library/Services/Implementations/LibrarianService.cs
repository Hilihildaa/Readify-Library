using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Data.Repositories.Interfaces;
using Library.DTOs;
using Library.Models.Entities;
using Library.Services.Interfaces;

namespace Library.Services.Implementations
{
    public class LibrarianService : ILibrarianService
    {
        private readonly ILibrarianRepository _librarianRepository;

        public LibrarianService(ILibrarianRepository librarianRepository)
        {
            _librarianRepository = librarianRepository;
        }

        //  گرفتن همه کتابدارها
        public async Task<IEnumerable<LibrarianDto>> GetAllLibrariansAsync()
        {
            var librarians = await _librarianRepository.GetAllAsync();
            return librarians.Select(MapToDto);
        }

        //  گرفتن کتابدار با ID
        public async Task<LibrarianDto?> GetLibrarianByIdAsync(int id)
        {
            var librarian = await _librarianRepository.GetByIdAsync(id);
            return librarian == null ? null : MapToDto(librarian);
        }

        // افزودن کتابدار جدید (با بررسی تکراری بودن)
        public async Task<LibrarianDto> AddLibrarianAsync(LibrarianDto dto)
        {
            var allLibrarians = await _librarianRepository.GetAllAsync();

            // بررسی تکراری بودن در فیلدهای کلیدی
            if (allLibrarians.Any(l =>
                l.Email == dto.Email ||
                l.PhoneNumber == dto.PhoneNumber ||
                l.UserName == dto.UserName))
            {
                throw new Exception("❌ اطلاعات وارد شده تکراری است. لطفاً مقادیر منحصربه‌فرد وارد کنید.");
            }

            var librarian = MapToEntity(dto);
            await _librarianRepository.AddAsync(librarian);
            return MapToDto(librarian);
        }

        //ویرایش کتابدار
        public async Task<LibrarianDto> UpdateLibrarianAsync(LibrarianDto dto)
        {
            var librarian = MapToEntity(dto);
            await _librarianRepository.UpdateAsync(librarian);
            return MapToDto(librarian);
        }

        // حذف کتابدار
        public async Task DeleteLibrarianAsync(int id)
        {
            await _librarianRepository.DeleteAsync(id);
        }

        // تبدیل Entity به DTO
        private LibrarianDto MapToDto(Librarian librarian)
        {
            return new LibrarianDto
            {
                LibrarianId = librarian.LibrarianId,
                FirstName = librarian.FirstName,
                LastName = librarian.LastName,
                Email = librarian.Email,
                PhoneNumber = librarian.PhoneNumber,
                UserName = librarian.UserName,
                Role = librarian.Role,
                EmploymentDate = librarian.EmploymentDate
            };
        }

        //تبدیل DTO به Entity
        private Librarian MapToEntity(LibrarianDto dto)
        {
            return new Librarian
            {
                LibrarianId = dto.LibrarianId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                UserName = dto.UserName,
                Role = dto.Role,
                EmploymentDate = dto.EmploymentDate,
                Password = "" 
            };
        }
    }
}
