using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Data.Repositories.Interfaces;
using Library.DTOs;
using Library.Models.Entities;
using Library.Services.Interfaces;

namespace Library.Services.Implementations
{
    public class PenaltyService : IPenaltyService
    {
        private readonly IPenaltyRepository _penaltyRepository;

        public PenaltyService(IPenaltyRepository penaltyRepository)
        {
            _penaltyRepository = penaltyRepository;
        }

        // گرفتن تمام جریمه‌ها
        public async Task<IEnumerable<PenaltyDto>> GetAllPenaltiesAsync()
        {
            var penalties = await _penaltyRepository.GetAllAsync();
            return penalties.Select(MapToDto);
        }

        // گرفتن جریمه با آیدی
        public async Task<PenaltyDto?> GetPenaltyByIdAsync(int id)
        {
            var penalty = await _penaltyRepository.GetByIdAsync(id);
            return penalty == null ? null : MapToDto(penalty);
        }

        //  افزودن جریمه جدید
        public async Task<PenaltyDto> AddPenaltyAsync(PenaltyDto dto)
        {
            var penalty = MapToEntity(dto);
            await _penaltyRepository.AddAsync(penalty);
            return MapToDto(penalty);
        }

        //  ویرایش جریمه
        public async Task<PenaltyDto> UpdatePenaltyAsync(PenaltyDto dto)
        {
            var penalty = MapToEntity(dto);
            await _penaltyRepository.UpdateAsync(penalty);
            return MapToDto(penalty);
        }

        // حذف جریمه
        public async Task DeletePenaltyAsync(int id)
        {
            await _penaltyRepository.DeleteAsync(id);
        }

        // دریافت جریمه‌های پرداخت‌نشده
        public async Task<IEnumerable<PenaltyDto>> GetUnpaidPenaltiesAsync()
        {
            var unpaidPenalties = await _penaltyRepository.GetUnpaidPenaltiesAsync();
            return unpaidPenalties.Select(MapToDto);
        }

        // متدهای مپ کردن بین Entity و DTO
        private PenaltyDto MapToDto(Penalty penalty)
        {
            return new PenaltyDto
            {
                Id = penalty.Id,
                Amount = penalty.Amount,
                Reason = penalty.Reason,
                IssuedDate = penalty.IssuedDate,  // ✅ fixed name (was IsUsedDate)
                IsPaid = penalty.IsPaid,
                BorrowId = penalty.BorrowId
            };
        }

        private Penalty MapToEntity(PenaltyDto dto)
        {
            return new Penalty
            {
                Id = dto.Id,
                Amount = dto.Amount,
                Reason = dto.Reason,
                IssuedDate = dto.IssuedDate,  // ✅ fixed name (was IsUsedDate)
                IsPaid = dto.IsPaid,
                BorrowId = dto.BorrowId
            };
        }
    }
}
