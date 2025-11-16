using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Data.Repositories.Interfaces;
using Library.DTOs;
using Library.Models.Entities;
using Library.Services.Interfaces;

namespace Library.Services.Implementations
{
    public class PublisherService : IPublisherService
    {
        private readonly IPublisherRepository _publisherRepository;

        public PublisherService(IPublisherRepository publisherRepository)
        {
            _publisherRepository = publisherRepository;
        }

        public async Task<IEnumerable<PublisherDto>> GetAllAsync()
        {
            var publishers = await _publisherRepository.GetAllAsync();
            return publishers.Select(MapToDto);
        }

        public async Task<PublisherDto?> GetByIdAsync(int id)
        {
            var publisher = await _publisherRepository.GetByIdAsync(id);
            return publisher == null ? null : MapToDto(publisher);
        }

        public async Task<PublisherDto> AddAsync(PublisherDto dto)
        {
            var all = await _publisherRepository.GetAllAsync();
            if (all.Any(p => p.Name == dto.Name))
                throw new Exception("Publisher already exists.");

            var publisher = MapToEntity(dto);
            await _publisherRepository.AddAsync(publisher);
            return MapToDto(publisher);
        }

        public async Task<PublisherDto> UpdateAsync(PublisherDto dto)
        {
            var publisher = MapToEntity(dto);
            await _publisherRepository.UpdateAsync(publisher);
            return MapToDto(publisher);
        }

        public async Task DeleteAsync(int id)
        {
            await _publisherRepository.DeleteAsync(id);
        }

        private PublisherDto MapToDto(Publisher publisher)
        {
            return new PublisherDto
            {
                PublisherId = publisher.PublisherId,
                Name = publisher.Name,
                Address = publisher.Address,
                PhoneNumber = publisher.PhoneNumber
            };
        }

        private Publisher MapToEntity(PublisherDto dto)
        {
            return new Publisher
            {
                PublisherId = dto.PublisherId,
                Name = dto.Name,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber
            };
        }
    }
}
