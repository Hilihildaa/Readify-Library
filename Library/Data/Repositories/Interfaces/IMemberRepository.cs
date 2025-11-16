using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Models.Entities;

namespace Library.Data.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<Member> GetByEmailAsync(string email);
        Task<IEnumerable<Member>> GetMembersWithBorrowedBooksAsync();
    }
}