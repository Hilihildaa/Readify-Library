using Library.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Library.Services.Interfaces
{
    public interface IPublisherService
    {
        Task<IEnumerable<PublisherDto>> GetAllAsync();
        Task<PublisherDto?> GetByIdAsync(int id);
        Task<PublisherDto> AddAsync(PublisherDto dto);
        Task<PublisherDto> UpdateAsync(PublisherDto dto);
        Task DeleteAsync(int id);
    }
}