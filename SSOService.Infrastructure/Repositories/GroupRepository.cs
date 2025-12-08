using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;
using SSOService.Infrastructure.Data;

namespace SSOService.Infrastructure.Repositories
{
  
    public class GroupRepository: IGroupRepository
    {
        private readonly SSODbContext _context;
        public GroupRepository(SSODbContext context) => _context = context;

        public async Task<Group?> GetByIdAsync(int id) => await _context.Groups.FindAsync(id);

        public async Task<List<Group>> GetAllAsync() => await _context.Groups.ToListAsync();

        public async Task AddAsync(Group group) => await _context.Groups.AddAsync(group);

        public async Task UpdateAsync(Group group)
        {
            _context.Groups.Update(group);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Group group)
        {
            _context.Groups.Remove(group);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
