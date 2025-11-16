using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Data.Repositories.Interfaces;
using Library.Models;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Data.Repositories.Implementations
{
    public class PublisherRepository : GenericRepository<Publisher>, IPublisherRepository
    {
        private readonly LibraryContext _context;

        public PublisherRepository(LibraryContext context) : base(context)
        {
            _context = context;
        }

        // 🔹 Get publisher by name (case-insensitive)
        public async Task<Publisher> GetPublisherByNameAsync(string name)
        {
            return await _context.Publishers
                .FirstOrDefaultAsync(p => p.Name.ToLower() == name.ToLower());
        }

        // 🔹 Get all publishers including their books
        public async Task<IEnumerable<Publisher>> GetPublishersWithBooksAsync()
        {
            return await _context.Publishers
                .Include(p => p.Books)
                .ToListAsync();
        }
    }
}