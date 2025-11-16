using Library.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.Data.Repositories.Interfaces
{
    public interface IPenaltyRepository : IGenericRepository<Penalty>
    {
        Task<IEnumerable<Penalty>> GetUnpaidPenaltiesAsync();
    }
}