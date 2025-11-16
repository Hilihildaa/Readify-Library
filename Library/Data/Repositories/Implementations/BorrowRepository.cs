using Library.Data.Repositories.Interfaces;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library.Data.Repositories.Implementations
{
    public class BorrowRepository : GenericRepository<Borrow>, IBorrowRepository
    {
        public BorrowRepository(LibraryContext context) : base(context) { }

        public async Task<IEnumerable<Borrow>> GetBorrowsByMemberIdAsync(int memberId)
        {
            return await Context.Borrows
                .Where(b => b.MemberId == memberId)
                .Include(b => b.Book)
                .ToListAsync();
        }

        public async Task<IEnumerable<Borrow>> GetOverdueBorrowsAsync()
        {
            return await Context.Borrows
                .Where(b => b.ReturnDate == null && b.DueDate < DateTime.Now)
                .Include(b => b.Member)
                .Include(b => b.Book)
                .ToListAsync();
        }

        public async Task<IEnumerable<Borrow>> GetUnpaidBorrowsAsync()
        {
            return await Context.Borrows
                .Where(b => b.PenaltyAmount > 0 && b.IsPaid == false)
                .Include(b => b.Member)
                .Include(b => b.Book)
                .ToListAsync();
        }

        public async Task<IEnumerable<Borrow>> GetBorrowsByReaderIdAsync(int readerId)
        {
            return await Context.Borrows
                .Where(b => b.ReaderId == readerId)
                .Include(b => b.Book)
                .ToListAsync();
        }
    }
}