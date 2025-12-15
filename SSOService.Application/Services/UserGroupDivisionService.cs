using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SSOService.Application.DTOs.User;
using SSOService.Application.DTOs.UserGroupDivision;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;

namespace SSOService.Application.Services
{
    public class UserGroupDivisionService : IUserGroupDivisionService
    {
        private readonly IUserGroupDivisionRepository _repository;
        private readonly IUserRepository _userRepository;

        public UserGroupDivisionService(IUserGroupDivisionRepository repository, IUserRepository userRepository)
        {
            _repository = repository;
            _userRepository = userRepository;
        }
        public async Task<List<UserReadDto>> GetUsersByGroupAndDivisionAsync(int groupId, int divisionId)
        {
            var userGroupRecords = await _repository.GetAllAsync();

            var userIds = userGroupRecords
                .Where(x => x.GroupId == groupId && x.DivisionId == divisionId)
                .Select(x => x.UserId)
                .ToList();
            if (!userIds.Any())
                return new List<UserReadDto>();


            var allUsers = await _userRepository.GetAllAsync();

            var result = allUsers
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new UserReadDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    GroupId = groupId,
                    DivisionId = divisionId
                })
                .ToList();

            return result;
        }

        public async Task<List<UserGroupDivisionDto>> GetGroupsAndDivisionsByUserIdAsync(int userId)
        {
            var userGroupRecords = await _repository.GetAllAsync();

            var result = userGroupRecords
                .Where(x => x.UserId == userId)
                .Select(x => new UserGroupDivisionDto
                {
                    GroupId = x.GroupId,
                    DivisionId = x.DivisionId
                })
                .ToList();

            return result;
        }
    }
}
