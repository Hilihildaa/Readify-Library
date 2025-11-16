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
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;

        public ReservationService(IReservationRepository reservationRepository)
        {
            _reservationRepository = reservationRepository;
        }

        //  گرفتن همه رزروها
        public async Task<IEnumerable<ReservationDto>> GetAllReservationsAsync()
        {
            var reservations = await _reservationRepository.GetAllAsync();
            return reservations.Select(MapToDto);
        }

        //  گرفتن رزرو خاص
        public async Task<ReservationDto?> GetReservationByIdAsync(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            return reservation == null ? null : MapToDto(reservation);
        }

        //  افزودن رزرو جدید (با بررسی تکراری نبودن)
        public async Task<ReservationDto> AddReservationAsync(ReservationDto dto)
        {
            var allReservations = await _reservationRepository.GetAllAsync();
            if (allReservations.Any(r =>
                r.BookId == dto.BookId &&
                r.MemberId == dto.MemberId &&
                r.IsActive))
            {
                throw new Exception("❌ این کاربر همین کتاب را قبلاً رزرو کرده و هنوز رزرو فعال دارد.");
            }

            var reservation = MapToEntity(dto);
            await _reservationRepository.AddAsync(reservation);
            return MapToDto(reservation);
        }

        //  ویرایش رزرو
        public async Task<ReservationDto> UpdateReservationAsync(ReservationDto dto)
        {
            var reservation = MapToEntity(dto);
            await _reservationRepository.UpdateAsync(reservation);
            return MapToDto(reservation);
        }

        // حذف رزرو
        public async Task DeleteReservationAsync(int id)
        {
            await _reservationRepository.DeleteAsync(id);
        }

        //  Mapping
        private ReservationDto MapToDto(Reservation reservation)
        {
            return new ReservationDto
            {
                ReservationId = reservation.ReservationId,
                MemberId = reservation.MemberId,
                BookId = reservation.BookId,
                ReservationDate = reservation.ReservationDate,
                ExpirationDate = reservation.ExpirationDate,
                IsActive = reservation.IsActive
            };
        }

        private Reservation MapToEntity(ReservationDto dto)
        {
            return new Reservation
            {
                ReservationId = dto.ReservationId,
                MemberId = dto.MemberId,
                BookId = dto.BookId,
                ReservationDate = dto.ReservationDate,
                ExpirationDate = dto.ExpirationDate,
                IsActive = dto.IsActive
            };
        }
    }
}
