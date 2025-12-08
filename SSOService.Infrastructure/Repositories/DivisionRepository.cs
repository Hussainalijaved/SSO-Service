using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SSOService.Domain.Entities;
using SSOService.Infrastructure.Data;
using SSOService.Application.Interfaces;

namespace SSOService.Infrastructure.Repositories
{
    
    public class DivisionRepository : IDivisionRepository
    {
        private readonly SSODbContext _context;
        public DivisionRepository(SSODbContext context)
        { 
            _context = context;
        }
            

        public async Task<Division?> GetByIdAsync(int id) => await _context.Divisions.FindAsync(id);

        public async Task<IEnumerable<Division>> GetAllAsync() => await _context.Divisions.ToListAsync();

        public async Task CreateAsync(Division division) => await _context.Divisions.AddAsync(division);

        public async Task UpdateAsync(Division division)
        {
            _context.Divisions.Update(division);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Division division)
        {
            _context.Divisions.Remove(division);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
