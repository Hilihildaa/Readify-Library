using Library.Data;
using Library.DTOs;
using Library.Models.Entities;
using Library.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly LibraryContext _context;

        public MemberService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MemberDto>> GetAllAsync()
        {
            var members = await _context.Members.ToListAsync();
            return members.Select(m => new MemberDto
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                PhoneNumber = m.PhoneNumber,
                JoinDate = m.JoinDate
            });
        }

        public async Task<MemberDto?> GetByIdAsync(int id)
        {
            var m = await _context.Members.FindAsync(id);
            if (m == null) return null;

            return new MemberDto
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                PhoneNumber = m.PhoneNumber,
                JoinDate = m.JoinDate
            };
        }

        public async Task<MemberDto> CreateAsync(MemberDto dto)
        {
            var m = new Member
            {
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                JoinDate = dto.JoinDate
            };

            _context.Members.Add(m);
            await _context.SaveChangesAsync();

            dto.Id = m.Id;
            return dto;
        }

        public async Task<bool> UpdateAsync(int id, MemberDto dto)
        {
            var m = await _context.Members.FindAsync(id);
            if (m == null) return false;

            m.Name = dto.Name;
            m.Email = dto.Email;
            m.PhoneNumber = dto.PhoneNumber;
            m.JoinDate = dto.JoinDate;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var m = await _context.Members.FindAsync(id);
            if (m == null) return false;

            _context.Members.Remove(m);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
