using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSOService.Application.DTOs.User;
using SSOService.Application.DTOs.UserGroupDivision;

namespace SSOService.Application.Interfaces
{
    public interface IUserGroupDivisionService
    {
        Task<List<UserReadDto>> GetUsersByGroupAndDivisionAsync(int groupId, int divisionId);
        Task<List<UserGroupDivisionDto>> GetGroupsAndDivisionsByUserIdAsync(int userId);
    }
}
