using System.Threading.Tasks;
using Library.Models.Entities;

namespace Library.Data.Repositories.Interfaces
{
    public interface ILibrarianRepository : IGenericRepository<Librarian>
    {
        Task<Librarian> GetByEmailAsync(string email);
        Task<Librarian> GetByUsernameAsync(string username);
        Task<object?> GetLibrarianByEmailAsync(string email);
    }
}