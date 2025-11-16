using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Models.Entities;

namespace Library.Data.Repositories.Interfaces
{
    public interface IReservationRepository : IGenericRepository<Reservation>
    {
        Task<IEnumerable<Reservation>> GetActiveReservationsAsync();
        Task<IEnumerable<Reservation>> GetReservationsByMemberIdAsync(int memberId);
        Task<IEnumerable<Reservation>> GetReservationsByBookIdAsync(int bookId);
    }
}