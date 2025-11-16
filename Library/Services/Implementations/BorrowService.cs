using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Data.Repositories.Interfaces;
using Library.DTOs;
using Library.Models.Entities;
using Library.Services.Interfaces;

namespace Library.Services.Implementations
{
    public class BorrowService : IBorrowService
    {
        private readonly IBorrowRepository _borrowRepository;

        public BorrowService(IBorrowRepository borrowRepository)
        {
            _borrowRepository = borrowRepository;
        }

        //  گرفتن همه‌ی امانت‌ها
        public async Task<IEnumerable<BorrowDto>> GetAllBorrowsAsync()
        {
            var borrows = await _borrowRepository.GetAllAsync();
            return borrows.Select(MapToDto);
        }

        // گرفتن امانت خاص
        public async Task<BorrowDto?> GetBorrowByIdAsync(int id)
        {
            var borrow = await _borrowRepository.GetByIdAsync(id);
            return borrow == null ? null : MapToDto(borrow);
        }

        // افزودن امانت جدید (با بررسی تکراری بودن)
        public async Task<BorrowDto> AddBorrowAsync(BorrowDto dto)
        {
            var allBorrows = await _borrowRepository.GetAllAsync();
            if (allBorrows.Any(b =>
                b.BookId == dto.BookId &&
                b.MemberId == dto.MemberId &&
                !b.IsReturned))
            {
                throw new Exception("❌ این کتاب هم‌اکنون توسط این عضو امانت گرفته شده و بازگردانده نشده است.");
            }

            var borrow = MapToEntity(dto);
            await _borrowRepository.AddAsync(borrow);
            return MapToDto(borrow);
        }

        //  ویرایش امانت
        public async Task<BorrowDto> UpdateBorrowAsync(BorrowDto dto)
        {
            var borrow = MapToEntity(dto);
            await _borrowRepository.UpdateAsync(borrow);
            return MapToDto(borrow);
        }

        //  حذف امانت
        public async Task DeleteBorrowAsync(int id)
        {
            await _borrowRepository.DeleteAsync(id);
        }

        //  Mapping
        private BorrowDto MapToDto(Borrow borrow)
        {
            return new BorrowDto
            {
                BorrowId = borrow.BorrowId,
                MemberId = borrow.MemberId,
                BookId = borrow.BookId,
                BorrowDate = borrow.BorrowDate,
                ReturnDate = borrow.ReturnDate,
                DueDate = borrow.DueDate,
                IsReturned = borrow.IsReturned
            };
        }

        private Borrow MapToEntity(BorrowDto dto)
        {
            return new Borrow
            {
                BorrowId = dto.BorrowId,
                MemberId = dto.MemberId,
                BookId = dto.BookId,
                BorrowDate = dto.BorrowDate,
                ReturnDate = dto.ReturnDate,
                DueDate = dto.DueDate,
                IsReturned = dto.IsReturned
            };
        }
    }
}
