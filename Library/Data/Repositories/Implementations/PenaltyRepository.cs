using System;
using Library.Data.Repositories.Interfaces;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Library.Data.Repositories.Implementations
{
    public class PenaltyRepository : GenericRepository<Penalty>, IPenaltyRepository
    {
        public PenaltyRepository(LibraryContext context) : base(context) { }

        public async Task<IEnumerable<Penalty>> GetUnpaidPenaltiesAsync()
        {
            return await Context.Penalties
                .Where(p => !p.IsPaid)
                .Include(p => p.Borrow)
                .ToListAsync();
        }
    }
}