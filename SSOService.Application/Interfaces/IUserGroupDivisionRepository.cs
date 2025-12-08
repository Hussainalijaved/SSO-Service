using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSOService.Domain.Entities;

namespace SSOService.Application.Interfaces
{
    public interface IUserGroupDivisionRepository
    {
        Task<UserGroupDivision?> GetByIdAsync(int id);
        Task<List<UserGroupDivision>> GetAllAsync();
        Task AddAsync(UserGroupDivision entity);
        Task UpdateAsync(UserGroupDivision entity);
        Task DeleteAsync(UserGroupDivision entity);
        Task SaveChangesAsync();
    }
}
