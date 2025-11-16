#nullable disable
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Data.Repositories.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly LibraryContext Context;
        private readonly DbSet<T> _dbSet;

        protected GenericRepository(LibraryContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            Context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync() =>
            await _dbSet.AsNoTracking().ToListAsync().ConfigureAwait(false);

        public async Task<T> GetByIdAsync(int id) =>
            await _dbSet.FindAsync(id).ConfigureAwait(false);

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity).ConfigureAwait(false);
            await Context.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            await Context.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id).ConfigureAwait(false);
            if (entity != null)
            {
                _dbSet.Remove(entity);
                await Context.SaveChangesAsync().ConfigureAwait(false);
            }
        }

        public async Task SaveAsync() =>
            await Context.SaveChangesAsync().ConfigureAwait(false);
    }
}