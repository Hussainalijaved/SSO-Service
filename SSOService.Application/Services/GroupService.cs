using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSOService.Application.DTOs.Group;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;

namespace SSOService.Application.Services
{
  
        public class GroupService : IGroupService
        {
            private readonly IGroupRepository _groupRepository;

            public GroupService(IGroupRepository groupRepository)
            {
                _groupRepository = groupRepository;
            }

            public async Task<GroupReadDto> GetByIdAsync(int id)
            {
                var group = await _groupRepository.GetByIdAsync(id);
                if (group == null)
                    throw new Exception("Group not found.");
            return new GroupReadDto
            {
                Id = group.Id,
                Name = group.Name,
                Description = group.Description
            };
        }

            public async Task<List<GroupReadDto>> GetAllAsync()
            {
                var groups = await _groupRepository.GetAllAsync();
            return groups
                .Select(g => new GroupReadDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description
                })
                .ToList();
        }

            public async Task<GroupReadDto> CreateAsync(GroupCreateDto dto)
            {
            var group = new Group
            {
                Name = dto.Name,
                Description = dto.Description
            };
            await _groupRepository.AddAsync(group);
                await _groupRepository.SaveChangesAsync();
            return new GroupReadDto
            {
                Id = group.Id,
                Name = group.Name,
                Description = group.Description
            };
        }

            public async Task<GroupReadDto> UpdateAsync(GroupUpdateDto dto)
            {
                var group = await _groupRepository.GetByIdAsync(dto.Id);
                if (group == null)
                    throw new Exception("Group not found.");

            group.Name = dto.Name;
            group.Description = dto.Description;

            await _groupRepository.UpdateAsync(group);
                await _groupRepository.SaveChangesAsync();

            return new GroupReadDto
            {
                Id = group.Id,
                Name = group.Name,
                Description = group.Description
            };
        }

            public async Task DeleteAsync(int id)
            {
                var group = await _groupRepository.GetByIdAsync(id);
                if (group == null)
                    throw new Exception("Group not found.");

                await _groupRepository.DeleteAsync(group);
                await _groupRepository.SaveChangesAsync();
            }
        }
    }
