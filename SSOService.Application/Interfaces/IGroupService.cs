using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSOService.Application.DTOs.Group;
using SSOService.Domain.Entities;

namespace SSOService.Application.Interfaces
{
    public interface IGroupService
    {
        Task<GroupReadDto> GetByIdAsync(int id);
        Task<List<GroupReadDto>> GetAllAsync();
        Task<GroupReadDto> CreateAsync(GroupCreateDto dto);
        Task<GroupReadDto> UpdateAsync(GroupUpdateDto dto);
        Task DeleteAsync(int id);
    }
}
