using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Models.Entities;

namespace Library.Data.Repositories.Interfaces
{
    public interface IBorrowRepository : IGenericRepository<Borrow>
    {
        Task<IEnumerable<Borrow>> GetBorrowsByMemberIdAsync(int memberId);
        Task<IEnumerable<Borrow>> GetOverdueBorrowsAsync();
        Task<IEnumerable<Borrow>> GetUnpaidBorrowsAsync();
        Task<IEnumerable<Borrow>> GetBorrowsByReaderIdAsync(int readerId);
    }
}

