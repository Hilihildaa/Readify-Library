using System;
using Library.Data.Repositories.Interfaces;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace Library.Data.Repositories.Implementations
{
    public class ReservationRepository : GenericRepository<Reservation>, IReservationRepository
    {
        public ReservationRepository(LibraryContext context) : base(context) { }

        public async Task<IEnumerable<Reservation>> GetActiveReservationsAsync()
        {
            return await Context.Reservations
                .Where(r => r.IsActive)
                .Include(r => r.Book)
                .Include(r => r.Member)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reservation>> GetReservationsByMemberIdAsync(int memberId)
        {
            return await Context.Reservations
                .Where(r => r.MemberId == memberId)
                .Include(r => r.Book)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reservation>> GetReservationsByBookIdAsync(int bookId)
        {
            return await Context.Reservations
                .Where(r => r.BookId == bookId)
                .Include(r => r.Member)
                .ToListAsync();
        }
    }
}