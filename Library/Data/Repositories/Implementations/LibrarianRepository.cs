using System;
using Library.Data.Repositories.Interfaces;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Library.Data.Repositories.Implementations
{
    public class LibrarianRepository : GenericRepository<Librarian>, ILibrarianRepository
    {
        public LibrarianRepository(LibraryContext context) : base(context) { }

        public async Task<Librarian> GetByEmailAsync(string email)
        {
            return await Context.Librarians.FirstOrDefaultAsync(l => l.Email == email);
        }

        public async Task<Librarian> GetByUsernameAsync(string username)
        {
            return await Context.Librarians.FirstOrDefaultAsync(l => l.UserName == username);
        }

        public Task<object?> GetLibrarianByEmailAsync(string email)
        {
            throw new NotImplementedException();
        }
    }
}