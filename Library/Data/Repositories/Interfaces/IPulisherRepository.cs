using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Models;
using Library.Models.Entities;

namespace Library.Data.Repositories.Interfaces
{
    public interface IPublisherRepository : IGenericRepository<Publisher>
    {
        // 🔹 Find publisher by name
        Task<Publisher> GetPublisherByNameAsync(string name);

        // 🔹 Get all publishers with their related books
        Task<IEnumerable<Publisher>> GetPublishersWithBooksAsync();
    }
}