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
    public class UserGroupDivisionRepository : IUserGroupDivisionRepository
    {
        private readonly SSODbContext _context;

        public UserGroupDivisionRepository(SSODbContext context)
        {
            _context = context;
        }
        public async Task<UserGroupDivision?> GetByIdAsync(int id)
        {
            return await _context.UserGroupDivisions.FindAsync(id);
        }

        public async Task<List<UserGroupDivision>> GetAllAsync()
        {
            return await _context.UserGroupDivisions.ToListAsync();
        }

        public async Task AddAsync(UserGroupDivision entity)
        {
            await _context.UserGroupDivisions.AddAsync(entity);
        }

        public async Task UpdateAsync(UserGroupDivision entity)
        {
            _context.UserGroupDivisions.Update(entity);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(UserGroupDivision entity)
        {
            _context.UserGroupDivisions.Remove(entity);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
