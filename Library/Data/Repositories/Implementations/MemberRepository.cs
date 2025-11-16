using System;
using Library.Data.Repositories.Interfaces;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Library.Data.Repositories.Implementations
{
    public class MemberRepository(LibraryContext context) : GenericRepository<Member>(context), IMemberRepository
    {
        public async Task<Member?>? GetByEmailAsync(string email)
        {
            return await Context.Members.FirstOrDefaultAsync(m => m.Email == email);
        }

        public async Task<IEnumerable<Member>> GetMembersWithBorrowedBooksAsync()
        {
            return await Context.Members.Include(m => m.Borrows).ThenInclude(b => b.Book).ToListAsync();
        }
    }
}