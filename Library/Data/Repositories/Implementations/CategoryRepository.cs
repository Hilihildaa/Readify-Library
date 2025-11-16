using System;
using Library.Data.Repositories.Interfaces;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.Data.Repositories.Implementations
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(LibraryContext context) : base(context) { }

        public async Task<Category> GetCategoryByNameAsync(string name)
        {
            return await Context.Categories.FirstOrDefaultAsync(c => c.Name == name);
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithBooksAsync()
        {
            return await Context.Categories.Include(c => c.Books).ToListAsync();
        }
    }
}