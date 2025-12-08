using System.Collections.Generic;
using System.Threading.Tasks;
using SSOService.Application.DTOs.User;

namespace SSOService.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserReadDto?> GetUserByIdAsync(int id);
        Task<IEnumerable<UserReadDto>> GetAllUsersAsync();
        Task<UserReadDto> AddAsync(UserCreateDto newUser);
        Task<bool> UpdateUserAsync(int id, UserUpdateDto updatedUser);
        Task<bool> DeleteAsync(int id);
    }
}
